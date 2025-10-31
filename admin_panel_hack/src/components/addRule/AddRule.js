'use client';

import styles from "./addRule.module.css";
import { useConfig, useConfigError } from "../ConfigContext";
import { useState } from "react";
import Input from "../input/Input";
import SelectMenu from "../selectMenu/SelectMenu";
import SubmitBtn from "../submitBtn/SubmitBtn";
import filtrationModes from "@/filtrationModes";

const initialMessages = {
    name: "",
    regExp: ""
};

export const addBtnStyle = {
    height: 56,
    width: 200,
    background: "#8E63EE99",
    borderRadius: "20px",
    boxShadow: "10px 10px 10px rgba(0, 0, 0, 0.3)",
    border: "none",
    color: "#fff",
    fontSize: "20px"
};

const AddRule = () => {
    const { panelConfig, setPanelConfig } = useConfig();
    const [messages, setMessages] = useState(initialMessages);
    const { loadConfigError } = useConfigError();

    const add = (e) => {
        e.preventDefault();
        setMessages(initialMessages);

        const formData = new FormData(e.target);
        const name = formData.get("name");
        const regExp = formData.get("regExp");
        let submit = true;

        const setErrorMessage = (key, message) => {
            setMessages(messages => ({...messages, [key]: message}));
            submit = false;
        }

        if (!name) setErrorMessage("name", "Вы не ввели название правила");
        if (!regExp) setErrorMessage("regExp", "Вы не ввели регулярное выражение");
        if (name in panelConfig) setErrorMessage("name", "Названия не могут повторятся");

        for (const [addedRegExp] of Object.values(panelConfig)) {
            if (regExp === addedRegExp) {
                setErrorMessage("regExp", "Регулярные выражения не могут повторятся");
                break;
            }
        }
        
        if (!submit) return;

        setPanelConfig(config => ({...config, [name]: [regExp, formData.get("mode"), true]}));
    }

    return (
        <form className={styles.form} onSubmit={add}>
            <Input
                placeholder="Введите название правила"
                name="name"
                message={messages.name}
                width={300}
                height={60}/>
            <Input
                placeholder="Введите регулярное выражение"
                name="regExp"
                message={messages.regExp}
                width={400}
                height={60}/>
            <SelectMenu
                values={filtrationModes}
                name="mode"
                defaultValue={filtrationModes[0]}>Режим</SelectMenu>
            <SubmitBtn style={addBtnStyle} disabled={loadConfigError}>Добавить</SubmitBtn>
        </form>
    );
}

export default AddRule;