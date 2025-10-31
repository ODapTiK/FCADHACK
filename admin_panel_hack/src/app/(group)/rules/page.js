import styles from "./page.module.css";
import Rules from "@/components/rules/Rules";

export default function Config() {
    return (
        <main className={styles.main}>
          <h1 style={{marginLeft: "40px"}}>Конфигурация</h1>
          <Rules/>
        </main>
    );
}