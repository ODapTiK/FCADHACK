'use client';

import { useState, useContext, createContext } from "react";
import { useToken } from "./AuthContext";
import { useRouter } from "next/navigation";

const Context = createContext();

const ConfigContext = ({ children }) => {
    //config: { name: [regExp: string, mode: string, isTurnedOn: boolean]

    const [currConfig, setCurrConfig] = useState(null);
    const [panelConfig, setPanelConfig] = useState(null);
    const [isCfgChanged, setIsCfgChanged] = useState(false);
    const [regExpErrors, setRegExpErrors] = useState({});
    const [loadConfigError, setLoadConfigError] = useState(false);
    const token = useToken();
    const router = useRouter();

    if (!token) return router.push("/unauthorized");

    const provider = {
        currConfig,
        setCurrConfig,
        panelConfig,
        setPanelConfig,
        isCfgChanged,
        setIsCfgChanged,
        regExpErrors,
        setRegExpErrors,
        loadConfigError,
        setLoadConfigError
    };

    return (
        <Context.Provider value={provider}>
            {children}
        </Context.Provider>
    );
}

export default ConfigContext;

export const useConfig = () => {
    const context = useContext(Context);
    const {
        panelConfig, setPanelConfig, currConfig,
        setCurrConfig, isCfgChanged, setIsCfgChanged
    } = context;

    return { 
        panelConfig, setPanelConfig, currConfig,
        setCurrConfig, isCfgChanged, setIsCfgChanged
    };
}

export const useConfigChanges = () => {
    const context = useContext(Context);
    const { panelConfig, setPanelConfig, currConfig, setCurrConfig } = context;

    return { panelConfig, setPanelConfig, currConfig, setCurrConfig };
}

export const useConfigError = () => {
    const context = useContext(Context);
    const { loadConfigError, setLoadConfigError } = context;

    return { loadConfigError, setLoadConfigError };
}

export const useRegExpError = () => {
    const context = useContext(Context);
    const { regExpErrors, setRegExpErrors } = context;

    return { regExpErrors, setRegExpErrors };
}