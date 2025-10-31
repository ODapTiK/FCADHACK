'use client';

import baseUrl from "@/baseUrl";
import styles from "./sourcesList.module.css";
import { useEffect } from "react";
import { useToken } from "../AuthContext";
import { useSources, useSourceError } from "../SourcesContext";
import useQuery from "@/hooks/query.hook";
import SourceItem from "../sourceItem/SourceItem";
import Loading from "../loading/Loading";

const SourcesList = () => {
    const { queryState, query } = useQuery();
    const { panelSources, setPanelSources, currSources, setCurrSources } = useSources();
    const { setLoadSourcesError } = useSourceError();
    const token = useToken();

    useEffect(() => {
        if (!currSources)
            query(`${baseUrl}DataSource`, "GET", null, { 'Authorization': `Bearer ${token}` })
                .then(res => {
                    const sources = {};

                    res.dataSources.forEach(item => {
                    const { name, source, isActive } = item;

                    sources[name] = [source, isActive];
                    });

                    setPanelSources(sources);
                    setCurrSources(sources);
                })
                .catch(() => setLoadSourcesError(true));
    }, []);

    switch (queryState) {
        case "pending": return <Loading/>;
        case "error": return <p style={{color: "red"}}>Ошибка загрузки источников</p>;
    }

    return (
        <div className={styles.sourcesList}>
            <p>Название</p>
            <p>URL источника</p>
            <p>Статус</p>
            <p>Удалить</p>
            {panelSources && Object.entries(panelSources).map(([name, [url, isTurnedOn]]) => (
                <SourceItem
                    key={name}
                    name={name}
                    url={url}
                    isTurnedOn={isTurnedOn}/>
            ))}
        </div>
    );
}

export default SourcesList;