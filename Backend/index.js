import mysql from 'mysql2/promise';
import express from 'express';

const app = express();
app.use(express.json());

const pool = mysql.createPool({
    host: 'localhost',
    user: 'root',
    password: '',
    database: 'fak_db'
});

app.get('/api/fak', async (req, res) => {
    try {
        const [rows] = await pool.query('SELECT `azon`,`faj`,`kormeret`,`meres`,nev, url FROM `fa` JOIN telepules ON telepules.id = fa.telepules_id;');
        res.status(200).json(rows);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Internal Server Error' });
    }
});

app.post('/api/fak', async (req, res) => {
    const { faj, kormeret, meres, telepules_id } = req.body;
    try {
        const [result] = await pool.query('INSERT INTO `fa` (`faj`, `kormeret`, `meres`, `telepules_id`) VALUES (?, ?, ?, ?)', [faj, kormeret, meres, telepules_id]);
        res.status(201).json({ id: result.insertId });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Internal Server Error' });
    }
});

app.delete('/api/fak/:id', async (req, res) => {
    const { id } = req.params;
    try {
        await pool.query('DELETE FROM `fa` WHERE `azon` = ?', [id]);
        res.status(204).send();
    }   catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Internal Server Error' });
    }
});

app.put('/api/fak/:id/url', async (req, res) => {
    const { id } = req.params;
    const { url } = req.body;
    try {
        await pool.query('UPDATE `fa` SET `url` = ? WHERE `azon` = ?', [url, id]);
        res.status(200).json({ message: 'URL updated successfully' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Internal Server Error' });
    }
});

app.listen(3000, () => {
    console.log('Server is running on port 3000');
});