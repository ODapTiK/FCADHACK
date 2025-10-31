'use client';

import { useState } from "react";
import { TextField } from "@mui/material";
import styles from "./input.module.css";

const fontFamily = "Roboto, sans-serif";

export const labelStyle = {
    fontFamily,
    top: "50%",
    left: "10px",
    transform: "translateY(-50%)",
    color: "#fff",
    fontSize: "18px"
};

export const helperStyle = {
    fontFamily,
    fontSize: "16px",
    "&.Mui-error": {
        color: "red"
    }
};

const Input = ({ placeholder, message, width, height, onChange = () => {}, ...props }) => {
    const [focus, setFocus] = useState(false);
    const [isVal, setIsVal] = useState(false);

    const onFocus = () => setFocus(true);
    const onBlur = () => setFocus(false);
    const checkIsVal = (e) => setIsVal(!!e.target.value);

    return (
        <div className={styles.wrapper} style={{width, height}}>
            <TextField
            sx={{
                width: "inherit",
                height: "inherit",
                "& .MuiInputLabel-root": labelStyle,
                "& .Mui-error": helperStyle,
                "& .MuiInputBase-root": {
                    width: "inherit",
                    height: "inherit",
                    background: "rgba(255, 255, 255, 0.2)",
                    backdropFilter: "blur(5px)",
                    borderRadius: "20px",
                    boxShadow: "10px 10px 10px rgba(0, 0, 0, 0.3)",
                    border: message ? "1px solid red" : "none"
                },
                "& .MuiOutlinedInput-notchedOutline": {
                    border: "none"
                },
                "& .MuiInputBase-input": {
                    color: "#fff",
                    fontFamily: "Roboto, sans-serif",
                    fontSize: "18px"
                }
            }}
            label={!focus && !isVal ? placeholder : null}
            error={!!message}
            {...props}
            helperText={message}
            onFocus={onFocus}
            onBlur={onBlur}
            onChange={(e) => {
                checkIsVal(e);
                onChange(e);
            }}/>
        </div>
    );
}

export default Input;