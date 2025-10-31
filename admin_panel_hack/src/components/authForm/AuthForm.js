'use client';

import baseUrl from "@/baseUrl";
import styles from "./authForm.module.css";
import { helperStyle } from "../input/Input";
import Loading from "../loading/Loading";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { useSetToken } from "../AuthContext";
import useQuery from "@/hooks/query.hook";
import Input from "../input/Input";
import SubmitBtn from "../submitBtn/SubmitBtn";
import { FormHelperText } from "@mui/material";
import PersonOutlineOutlinedIcon from '@mui/icons-material/PersonOutlineOutlined';
import LockOutlinedIcon from '@mui/icons-material/LockOutlined';
import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined';
import VisibilityOffOutlinedIcon from '@mui/icons-material/VisibilityOffOutlined';

const eyeStyle = {
    fontSize: "40px",
    color: "rgba(255, 255, 255, 0.6)"
}

const AuthForm = () => {
    const router = useRouter();
    const [access, setAccess] = useState("");
    const [show, setShow] = useState(false);
    const { query, queryState, resetQueryState } = useQuery();
    const setToken = useSetToken();

    const toggleShow = () => setShow(show => !show);

    const handleSubmit = async (e) => {
        e.preventDefault();
        setAccess("");

        const formData = new FormData(e.target);
        const login = formData.get("login"),
            password = formData.get("password");
        
        query(`${baseUrl}Admin/Auth?Login=${login}&Password=${password}`)
            .then(res => {
                setToken(res);
                router.push("/rules");
            })
            .catch(err => {
                if (err.message == 401) {
                    setAccess("forbidden");
                }

                setTimeout(resetQueryState, 2000);
            });
    }

    return (
        <form className={styles.form} onSubmit={handleSubmit}>
            <Input type="text" name="login" placeholder={
                <div className={styles.inputLabel}>
                    <PersonOutlineOutlinedIcon style={{fontSize: "50px"}}/>
                    <p>Логин</p>
                </div>
            }/>
            <div className={styles.wrapper}>
                <Input type={show ? "text" : "password"} name="password" placeholder={
                    <div className={styles.inputLabel}>
                        <LockOutlinedIcon style={{fontSize: "50px"}}/>
                        <p>Пароль</p>
                    </div>
                }/>
                <div className={styles.passwordControl} onClick={toggleShow}>
                    {show ? 
                    <VisibilityOffOutlinedIcon style={eyeStyle}/> :
                    <VisibilityOutlinedIcon style={eyeStyle}/>}
                </div>
            </div>
            <div style={{marginTop: "40px"}}>
                {queryState === "pending" ? <Loading/> :
                <SubmitBtn
                    disabled={queryState === "error" || (queryState === "fulfilled" && access)}
                >Войти</SubmitBtn>}
                {queryState === "error" && access !== "forbidden" &&
                <FormHelperText sx={helperStyle} error>Произошла ошибка</FormHelperText>}
                {access === "forbidden" &&
                <FormHelperText sx={helperStyle} error>Доступ запрещён</FormHelperText>}
                {queryState === "fulfilled" &&
                <FormHelperText
                    sx={{...helperStyle, color: "green"}}
                >Доступ разрешён, загружаем панель...</FormHelperText>}
            </div>
        </form>
    );
}

export default AuthForm;