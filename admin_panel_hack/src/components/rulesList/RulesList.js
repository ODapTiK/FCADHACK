'use client';

import baseUrl from "@/baseUrl";
import styles from "./rulesList.module.css";
import { useEffect } from "react";
import { useToken } from "../AuthContext";
import { useConfig, useConfigError } from "../ConfigContext";
import useQuery from "@/hooks/query.hook";
import RuleItem from "../ruleItem/RuleItem";
import Loading from "../loading/Loading";

const RulesList = () => {
    const { queryState, query } = useQuery();
    const { panelConfig, setPanelConfig, currConfig, setCurrConfig } = useConfig();
    const { setLoadConfigError } = useConfigError();
    const token = useToken();

    useEffect(() => {
        if (!currConfig)
            query(`${baseUrl}FiltrationRule`, "GET", null, { 'Authorization': `Bearer ${token}` })
                .then(res => {
                    const config = {};

                    res.filtrationRules.forEach(rule => {
                        const { name, regularExpression, filtrationType, isActive } = rule;
                        const mode = (() => {
                            switch (filtrationType) {
                                case "filter": return "Фильтрация";
                                case "masking": return "Маскирование";
                                case "deleting": return "Удаление";
                            }
                        })();

                        config[name] = [regularExpression, mode, isActive];
                    });

                    setCurrConfig(config);
                    setPanelConfig(config);
                })
                .catch(() => setLoadConfigError(true));
    }, []);

    switch (queryState) {
        case "pending": return <Loading/>;
        case "error": return <p style={{color: "red"}}>Ошибка загрузки конфигурации</p>;
    }

    return (
        <div className={styles.rulesList}>
            <p>Название</p>
            <p>Регулярное выражение</p>
            <p>Режим</p>
            <p>Статус</p>
            <p>Удалить</p>
            {panelConfig && Object.entries(panelConfig).map(([name, [regExp, mode, isTurnedOn]]) => (
                <RuleItem
                    key={name}
                    name={name}
                    regExp={regExp}
                    mode={mode}
                    isTurnedOn={isTurnedOn}/>
            ))}
        </div>
    );
}

export default RulesList;