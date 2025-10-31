import { Select, MenuItem } from "@mui/material";

export const openMenu = () => {
    document.scrollingElement.style.overflow = "hidden";
}

export const closeMenu = () => {
    document.scrollingElement.style.overflow = "auto";
}

export const selectStyle = {
    width: 200,
    background: "rgba(255, 255, 255, 0.2)",
    backdropFilter: "blur(5px)",
    borderRadius: "20px",
    boxShadow: "10px 10px 10px rgba(0, 0, 0, 0.3)",
    "& .MuiOutlinedInput-notchedOutline": {
        border: "none"
    },
    "& .MuiInputBase-input": {
        color: "#fff",
        fontFamily: "Roboto, sans-serif",
        fontSize: "18px",
        display: "flex",
        justifyContent: "center",
        alignItems: "center"
    },
    "& .MuiSvgIcon-root": {
        color: "#fff"
    }
};

export const MenuProps = {
    PaperProps: {
        style: {
            backgroundColor: "#2A2A2A",
            color: "#fff"
        }
    }
};

const SelectMenu = ({ children, values, defaultValue, ...props }) => {
    const renderMenuItems = () => values.map(value => (
        <MenuItem 
            key={value} 
            value={value}
            sx={{"&.Mui-selected": {fontWeight: 550}}}>{value}</MenuItem>
    ));

    const menuItems = renderMenuItems();

    return (
        <div>
            <Select
                sx={selectStyle}
                defaultValue={defaultValue || ""}
                onOpen={openMenu}
                onClose={closeMenu}
                MenuProps={MenuProps}
                {...props}>
                {menuItems}
            </Select>
        </div>
    );
}

export default SelectMenu;