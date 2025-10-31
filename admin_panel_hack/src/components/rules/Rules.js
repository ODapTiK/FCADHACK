'use client';

import baseUrl from "@/baseUrl";
import styles from "./rules.module.css";
import { helperStyle } from "../input/Input";
import { useRouter } from "next/navigation";
import { useEffect } from "react";
import { useConfig, useRegExpError } from "../ConfigContext";
import { useToken } from "../AuthContext";
import useQuery from "@/hooks/query.hook";
import { FormHelperText } from "@mui/material";
import UploadIcon from "../UploadIcon";
import AddRule from "../addRule/AddRule";
import RulesList from "../rulesList/RulesList";
import Loading from "../loading/Loading";

export const checkChanges = (currItems, panelItems, errors, setter) => {
    if (Object.keys(errors).length || !currItems || !panelItems) return;
    if (Object.keys(currItems).length !== Object.keys(panelItems).length) return setter(true);

    for (const key in currItems) {
        if (!(key in panelItems)) return setter(true);

        const currVal = currItems[key], panelVal = panelItems[key];

        for (let i = 0; i < currVal.length; i++) {
            if (currVal[i] !== panelVal[i]) return setter(true);
        }
    }

    setter(false);
}

export const uploadBtnStyle = {
    height: 56,
    width: "100%",
    background: "#8E63EE99",
    borderRadius: "20px",
    boxShadow: "10px 10px 10px rgba(0, 0, 0, 0.3)",
    border: "none",
    color: "#fff",
    fontSize: "20px",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    gap: "40px"
};

const Rules = () => {
    const {
        panelConfig, currConfig,
        setCurrConfig, isCfgChanged, setIsCfgChanged
    } = useConfig();
    const { regExpErrors } = useRegExpError();
    const { queryState, query, resetQueryState } = useQuery();
    const token = useToken();
    const router = useRouter();

    if (!token) return router.push("/unauthorized");

    useEffect(() => {
        checkChanges(currConfig, panelConfig, regExpErrors, setIsCfgChanged);
    }, [currConfig, panelConfig]);

    const sendConfig = () => {
        const body = {
            added: [],
            changed: [],
            deleted: Object.keys(currConfig).filter(key => !(key in panelConfig))
        };

        for (const name in panelConfig) {
            const [regularExpression, mode, isActive] = panelConfig[name];
            const filtrationType = (() => {
                switch (mode) {
                    case "Маскирование": return "masking";
                    case "Фильтрация": return "filter";
                    case "Удаление": return "deleting";
                }
            })();
            const obj = { name, regularExpression, filtrationType, isActive };

            if (!(name in currConfig)) {
                body.added.push(obj);
            } else {
                const [r, m, i] = currConfig[name];

                if (regularExpression !== r || mode !== m || isActive !== i) {
                    body.changed.push(obj);
                }
            }
        }

        query(`${baseUrl}FiltrationRule`, "PUT", JSON.stringify(body), { "Authorization": `Bearer ${token}` })
            .then(() => setCurrConfig(panelConfig))
            .finally(() => setTimeout(resetQueryState, 2000));
    }

    return (
        <div className={styles.ruleWrapper}>
            <h2 style={{marginLeft: "40px"}}>Добавление правил</h2>
            <AddRule/>
            <h2 style={{marginLeft: "40px", marginBlock: "50px"}}>Список правил</h2>
            <RulesList/>
            <div className={styles.bottom}>
                {queryState === "pending" ? <Loading/> : 
                <button
                    disabled={!isCfgChanged || Object.keys(regExpErrors).length || queryState !== "idle"}
                    style={uploadBtnStyle}
                    onClick={sendConfig}>
                        <UploadIcon/>
                        <p>Отправить конфигурацию</p>
                    </button>}
                {queryState === "error" &&
                <FormHelperText sx={helperStyle} error>Произошла ошибка</FormHelperText>}
                {queryState === "fulfilled" &&
                <FormHelperText sx={{...helperStyle, color: "green"}}>Конфигурация обновлена</FormHelperText>}
            </div>
        </div>
    );
}

export default Rules;