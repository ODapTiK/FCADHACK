import { useConfig, useRegExpError } from "../ConfigContext";
import { Switch } from "@mui/material";
import SelectMenu from "../selectMenu/SelectMenu";
import Input from "../input/Input";
import DeleteIcon from "../DeleteIcon";
import filtrationModes from "@/filtrationModes";

export const switchStyle = {
    "& .MuiSwitch-thumb": {
        color: "#fff"
    }
};

const RuleItem = ({ name, regExp, mode, isTurnedOn }) => {
    const { panelConfig, setPanelConfig } = useConfig();
    const { regExpErrors, setRegExpErrors } = useRegExpError();

    const changeValue = (value, index) => setPanelConfig(config => {
        const values = [...config[name]];

        values[index] = value;

        return {...config, [name]: values};
    });

    const removeRegExpError = (name) => setRegExpErrors(errors => {
        const newErrors = {...errors};

        delete newErrors[name];

        return newErrors;
    });

    const setError = (message) => setRegExpErrors(errors => ({...errors, [name]: message}));

    const changeRegExp = (e) => {
        changeValue(e.target.value, 0);

        if (!e.target.value) return setError("Регулярное выражение не может быть пустым");

        for (const [addedRegExp] of Object.values(panelConfig)) {
            if (e.target.value === addedRegExp) {
                return setError("Регулярные выражения не могут повторятся");
            }
        }

        removeRegExpError(name);
    }

    const changeMode = (e) => changeValue(e.target.value, 1);
    const toggle = (e) => changeValue(e.target.checked, 2);
    const remove = () => {
        setPanelConfig(config => {
            const newConfig = Object.fromEntries(Object.entries(config));

            delete newConfig[name];

            return newConfig;
        });

        removeRegExpError(name);

        for (const key in panelConfig) {
            const [keyRegExp] = panelConfig[key];

            if (regExp === keyRegExp) {
                removeRegExpError(key);
            }
        }
    }

    return (
        <>
            <p>{name}</p>
            <Input
                value={regExp}
                message={regExpErrors[name] || ""}
                onChange={changeRegExp}
                height={59}/>
            <SelectMenu
                values={filtrationModes}
                value={mode}
                onChange={changeMode}/>
            <Switch sx={{
                ...switchStyle,
                "& .Mui-checked+.MuiSwitch-track": {
                    backgroundColor: "#9f73ff !important"
                }
            }} checked={isTurnedOn} onChange={toggle}/>
            <div style={{cursor: "pointer"}} onClick={remove}>
                <DeleteIcon/>
            </div>
        </>
    );
}

export default RuleItem;