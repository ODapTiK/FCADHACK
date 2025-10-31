import { switchStyle } from "../ruleItem/RuleItem";
import { useSources, useSourceError } from "../SourcesContext";
import { Switch } from "@mui/material";
import DeleteIcon from "../DeleteIcon";
import Input from "../input/Input";

const SourceItem = ({ name, url, isTurnedOn }) => {
    const { panelSources, setPanelSources } = useSources();
    const { sourceErrors, setSourceErrors } = useSourceError();

    const changeValue = (value, index) => setPanelSources(sources => {
        const values = [...sources[name]];

        values[index] = value;

        return {...sources, [name]: values};
    });

    const removeSourceError = (name) => setSourceErrors(errors => {
        const newErrors = {...errors};

        delete newErrors[name];

        return newErrors;
    });

    const setError = (message) => setSourceErrors(errors => ({...errors, [name]: message}));

    const changeUrl = (e) => {
        changeValue(e.target.value, 0);

        if (!e.target.value) return setError("URL не может быть пустым");

        for (const [url] of Object.values(panelSources)) {
            if (e.target.value === url) {
                return setError("URL не могут повторятся");
            }
        }

        removeSourceError(name);
    }

    const toggle = (e) => changeValue(e.target.checked, 1);
    const remove = () => {
        setPanelSources(sources => {
            const newSources = Object.fromEntries(Object.entries(sources));

            delete newSources[name];

            return newSources;
        });

        removeSourceError(name);

        for (const key in panelSources) {
            const [keyUrl] = panelSources[key];

            if (url === keyUrl) {
                removeSourceError(key);
            }
        }
    }

    return (
        <>
            <p>{name}</p>
            <Input
                value={url}
                message={sourceErrors[name] || ""}
                onChange={changeUrl}
                height={59}/>
            <Switch sx={{
                ...switchStyle,
                "& .Mui-checked+.MuiSwitch-track": {
                    backgroundColor: "rgb(255 255 0) !important"
                }
            }} checked={isTurnedOn} onChange={toggle}/>
            <div style={{cursor: "pointer"}} onClick={remove}>
                <DeleteIcon/>
            </div>
        </>
    );
}

export default SourceItem;