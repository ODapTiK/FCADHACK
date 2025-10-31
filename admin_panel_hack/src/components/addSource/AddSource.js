'use client';

import styles from "./addSource.module.css";
import { addBtnStyle } from "../addRule/AddRule";
import Input from "../input/Input";
import SubmitBtn from "../submitBtn/SubmitBtn";
import { useSources, useSourceError } from "../SourcesContext";
import { useState } from "react";

const initialMessages = {
    name: "",
    url: ""
};

const AddSource = () => {
    const { panelSources, setPanelSources } = useSources();
    const { loadSourcesError } = useSourceError();
    const [messages, setMessages] = useState(initialMessages);

    const add = (e) => {
        e.preventDefault();
        setMessages(initialMessages);

        const formData = new FormData(e.target);
        const name = formData.get("name");
        const url = formData.get("url");
        let submit = true;

        const setErrorMessage = (key, message) => {
            setMessages(messages => ({...messages, [key]: message}));
            submit = false;
        }

        if (!name) setErrorMessage("name", "Вы не ввели название источника");
        if (!url) setErrorMessage("url", "Вы не ввели URL источника");
        if (name in panelSources) setErrorMessage("name", "Названия не могут повторятся");

        for (const [addedUrl] of Object.values(panelSources)) {
            if (url === addedUrl) {
                setErrorMessage("url", "URL источников не могут повторятся");
                break;
            }
        }
        
        if (!submit) return;

        setPanelSources(sources => ({...sources, [name]: [url, true]}));
    }

    return (
        <form className={styles.form} onSubmit={add}>
            <Input
                placeholder="Введите название источника"
                name="name"
                message={messages.name}
                width={400}
                height={60}/>
            <Input
                placeholder="Введите URL источника"
                name="url"
                message={messages.url}
                width={550}
                height={60}/>
            <SubmitBtn 
                style={{...addBtnStyle, backgroundColor: "rgba(226, 226, 41, 0.9)", color: "#000"}} 
                disabled={loadSourcesError}>Добавить</SubmitBtn>
        </form>
    );
}

export default AddSource;