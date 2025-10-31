'use client';

import baseUrl from "@/baseUrl";
import styles from "./sources.module.css";
import { helperStyle } from "../input/Input";
import { uploadBtnStyle } from "../rules/Rules";
import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useSources, useSourceError } from "../SourcesContext";
import { useToken } from "../AuthContext";
import { checkChanges } from "../rules/Rules";
import useQuery from "@/hooks/query.hook";
import { FormHelperText } from "@mui/material";
import UploadIcon from "../UploadIcon";
import AddSource from "../addSource/AddSource";
import SourcesList from "../sourcesList/SourcesList";
import Loading from "../loading/Loading";

const Sources = () => {
    const {
        panelSources, currSources,
        setCurrSources, areSourcesChanged, setAreSourcesChanged
    } = useSources();
    const { sourceErrors } = useSourceError();
    const { queryState, query, resetQueryState } = useQuery();
    const token = useToken();
    const router = useRouter();

    if (!token) return router.push("/unauthorized");

    useEffect(() => {
        checkChanges(currSources, panelSources, sourceErrors, setAreSourcesChanged);
    }, [currSources, panelSources]);

    const sendSources = () => {
        const body = {
            added: [],
            changed: [],
            deleted: Object.keys(currSources).filter(key => !(key in panelSources))
        };

        for (const name in panelSources) {
            const [source, isActive] = panelSources[name];
            const obj = { name, source, isActive };

            if (!(name in currSources)) {
                body.added.push(obj);
            } else {
                const [s, i] = currSources[name];

                if (source !== s || isActive !== i) {
                    body.changed.push(obj);
                }
            }
        }
        
        query(`${baseUrl}DataSource`, "PUT", JSON.stringify(body), { "Authorization": `Bearer ${token}` })
            .then(() => setCurrSources(panelSources))
            .finally(() => setTimeout(resetQueryState, 2000));
    }

    return (
        <div className={styles.sourceWrapper}>
            <h2 style={{marginLeft: "40px"}}>Добавление источника</h2>
            <AddSource/>
            <h2 style={{marginLeft: "40px", marginBlock: "50px"}}>Список источников</h2>
            <SourcesList/>
            <div className={styles.bottom}>
                {queryState === "pending" ? <Loading/> : 
                <button
                    disabled={!areSourcesChanged || Object.keys(sourceErrors).length || queryState !== "idle"}
                    style={{...uploadBtnStyle, backgroundColor: "rgba(226, 226, 41, 0.9)", color: "#000"}}
                    onClick={sendSources}>
                        <UploadIcon color="#000"/>
                        <p>Отправить источники</p>
                    </button>}
                {queryState === "error" &&
                <FormHelperText sx={helperStyle} error>Произошла ошибка</FormHelperText>}
                {queryState === "fulfilled" &&
                <FormHelperText sx={{...helperStyle, color: "green"}}>Источники обновлены</FormHelperText>}
            </div>
        </div>
    );
}

export default Sources;