'use client';

import baseUrl from "@/baseUrl";
import styles from "./register.module.css";
import { useRouter } from "next/navigation";
import { useState, useEffect, Fragment } from "react";
import { useToken } from "../AuthContext";
import useQuery from "@/hooks/query.hook";
import { FormControlLabel, Checkbox } from "@mui/material";
import supportLevels from "@/supportLevels";
import UncheckedIcon from "../UncheckedIcon";
import CheckedIcon from "../CheckedIcon";
import Input from "../input/Input";
import Loading from "../loading/Loading";

const Register = () => {
    const [messages, setMessages] = useState([]);
    const [login, setLogin] = useState("");
    const [email, setEmail] = useState("");
    const [checkedSupportLevels, setCheckedSupportLevels] = useState(supportLevels);
    const { queryState, query } = useQuery();
    const token = useToken();
    const router = useRouter();

    if (!token) return router.push("/unauthorized");

    useEffect(() => {
        query(`${baseUrl}Support`, "GET", null, { 'Authorization': `Bearer ${token}` })
            .then(res => setMessages(res.filteredMessageLog));
    }, []);

    const onLoginChange = (e) => setLogin(e.target.value);
    const onEmailChange = (e) => setEmail(e.target.value);

    const toggleSupportLevel = (e) => {
        if (e.target.checked) {
            setCheckedSupportLevels(levels => [...levels, e.target.value]);
        } else {
            setCheckedSupportLevels(levels => levels.filter(item => item !== e.target.value));
        }
    }

    const renderCheckboxFields = () => supportLevels.map(item => (
        <FormControlLabel
            key={item}
            control={<Checkbox
                        value={item}
                        onChange={toggleSupportLevel}
                        icon={<UncheckedIcon/>}
                        checkedIcon={<CheckedIcon/>}
                        disableRipple
                        defaultChecked/>}
            label={item}
            sx={{
                "& .MuiFormControlLabel-label": { fontSize: "18px" },
                width: "fit-content"
            }}
        />
    ));

    const renderMessages = () => messages.filter(item => {
        const { login: l, email: e, supportLevel: s } = item;
        
        return l.includes(login) && e.includes(email) && checkedSupportLevels.includes(s);
    }).map((item, i) => {
        const { email, login, message, supportLevel } = item;

        return (
            <Fragment key={i}>
                <p style={{textDecoration: "underline"}}>{email}</p>
                <p className={styles.field}>{login}</p>
                <p className={styles.field}>{message}</p>
                <p className={styles.field}>{supportLevel}</p>
            </Fragment>
        );
    });

    const filters = renderCheckboxFields();
    const messageEls = renderMessages();
    const messageList = (() => {
        switch (queryState) {
            case "pending": return <Loading/>;
            case "error": return <p style={{color: "red"}}>Не удалось загрузить сообщения</p>;
        }

        return (
            <div className={styles.messagesList}>
                <p>E-mail</p>
                <p>Логин</p>
                <p>Текст сообщения</p>
                <p style={{textAlign: "center"}}>Уровень поддержки</p>
                {messageEls}
            </div>
        );
    })();

    return (
        <>
            <div className={styles.filters}>
                <div className={styles.checkboxesWrapper}>
                    <h2>Фильтрация по уровню поддержки</h2>
                    {filters}
                </div>
                <div className={styles.inputsWrapper}>
                    <h2>Фильтрация по email и логину</h2>
                    <Input 
                        placeholder="Email"
                        width={300}
                        height={60}
                        onChange={onEmailChange}/>
                    <Input 
                        placeholder="Логин"
                        width={300}
                        height={60}
                        onChange={onLoginChange}/>
                </div>
            </div>
            <div>
                <h2 style={{margin: "0 0 50px 50px"}}>Список сообщений</h2>
                {messageList}
            </div>
        </>
    );
}

export default Register;