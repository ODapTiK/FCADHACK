import styles from "./page.module.css";
import AuthForm from "@/components/authForm/AuthForm";

export default function Home() {
  return (
    <main className={styles.main}>
      <section className={styles.mi6Server}>
        <p className={styles.title}>MI-6 SERVER</p>
        <p style={{fontWeight: 550, fontSize: "20px"}}>Рады видеть вас снова!</p>
      </section>
      <AuthForm/>
    </main>
  );
}