import styles from "./page.module.css";
import Register from "@/components/register/Register";

const RegisterPage = () => {
    return (
        <main className={styles.main}>
          <h1 style={{marginLeft: "58px"}}>Журнал сообщений</h1>
          <Register/>
        </main>
    );
}

export default RegisterPage;