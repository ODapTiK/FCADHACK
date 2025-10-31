'use client';

import { useState, useContext, createContext } from "react";

const Context = createContext();

const AuthContext = ({ children }) => {
    const [token, setToken] = useState("");
    
    return (
        <Context.Provider value={{token, setToken}}>
            {children}
        </Context.Provider>
    );
}

export default AuthContext;

export const useToken = () => useContext(Context).token;
export const useSetToken = () => useContext(Context).setToken;