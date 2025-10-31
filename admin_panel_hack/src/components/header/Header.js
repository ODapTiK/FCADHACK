'use client';

import styles from "./header.module.css";
import { selectStyle } from "../selectMenu/SelectMenu";
import { MenuProps } from "../selectMenu/SelectMenu";
import Link from "next/link";
import { Select, MenuItem } from "@mui/material";
import { openMenu, closeMenu } from "../selectMenu/SelectMenu";
import { usePathname } from "next/navigation";
import { useState } from "react";

const pageUrls = [
    ["/rules", "Конфигурация"],
    ["/sources", "Источники данных"],
    ["/register", "Журнал сообщений"]
];

const Header = () => {
    const pathname = usePathname();
    const [choice, setChoice] = useState(pathname);

    const renderMenuItems = () => pageUrls.map(([url, text]) => (
        <MenuItem 
            key={url} 
            value={url}
            sx={{"&.Mui-selected": {fontWeight: 550}, padding: 0}}>
            <Link href={url} className={styles.link}>{text}</Link>
        </MenuItem>
    ));

    const menuItems = renderMenuItems();

    const color = (() => {
        switch (choice) {
            case "/rules": return "#8E63EE99";
            case "/sources": return "rgba(226, 226, 41, 0.9)";
            default: return "#D351E1";
        }
    })();

    return (
        <header className={styles.header}>
            <Select
                sx={{
                    ...selectStyle,
                    background: `linear-gradient(0.25turn, #2A2A2A, 70%, ${color})`,
                    width: 250,
                    height: 60
                }}
                value={choice}
                onOpen={openMenu}
                onClose={closeMenu}
                onChange={(e) => setChoice(e.target.value)}
                MenuProps={MenuProps}>
                {menuItems}
            </Select>
            <div className={styles.title}>MI-6 SERVER</div>
            <div style={{width: 200}}/>
        </header>
    );
}

export default Header;