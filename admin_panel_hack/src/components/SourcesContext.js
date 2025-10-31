'use client';

import { useState, useContext, createContext } from "react";
import { useToken } from "./AuthContext";
import { useRouter } from "next/navigation";

const Context = createContext();

const SourcesContext = ({ children }) => {
    //sources: { name: [url: string, isTurnedOn: boolean] }

    const [currSources, setCurrSources] = useState(null);
    const [panelSources, setPanelSources] = useState(null);
    const [areSourcesChanged, setAreSourcesChanged] = useState(false);
    const [sourceErrors, setSourceErrors] = useState({});
    const [loadSourcesError, setLoadSourcesError] = useState(false);
    const token = useToken();
    const router = useRouter();

    if (!token) return router.push("/unauthorized");

    const provider = {
        currSources,
        setCurrSources,
        panelSources,
        setPanelSources,
        areSourcesChanged,
        setAreSourcesChanged,
        sourceErrors,
        setSourceErrors,
        loadSourcesError,
        setLoadSourcesError
    }

    return (
        <Context.Provider value={provider}>
            {children}
        </Context.Provider>
    );
}

export default SourcesContext;

export const useSources = () => {
    const context = useContext(Context);
    const {
        panelSources, setPanelSources, currSources,
        setCurrSources, areSourcesChanged, setAreSourcesChanged
    } = context;

    return {
        panelSources, setPanelSources, currSources,
        setCurrSources, areSourcesChanged, setAreSourcesChanged
    };
}

export const useSourceError = () => {
    const context = useContext(Context);
    const { sourceErrors, setSourceErrors, loadSourcesError, setLoadSourcesError } = context;

    return { sourceErrors, setSourceErrors, loadSourcesError, setLoadSourcesError };
}