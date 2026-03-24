package com.example.plantreningowy;

import androidx.appcompat.app.AppCompatActivity;

import android.content.Intent;
import android.os.Bundle;
import android.widget.*;

public class SummaryActivity extends AppCompatActivity {

    private TextView textSummary;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_summary);

        textSummary = findViewById(R.id.textSummary);

        Intent intent = getIntent();

        String name = intent.getStringExtra(MainActivity.EXTRA_NAME);
        String type = intent.getStringExtra(MainActivity.EXTRA_TYPE);
        boolean intense = intent.getBooleanExtra(MainActivity.EXTRA_INTENSE, false);

        String summary = "Nazwa: " + name +
                "\nTyp: " + type +
                "\nIntensywny: " + (intense ? "Tak" : "Nie");

        textSummary.setText(summary);

        Button btnConfirm = findViewById(R.id.btnConfirm);
        Button btnCancel = findViewById(R.id.btnCancel);

        btnConfirm.setOnClickListener(v -> {
            setResult(RESULT_OK);
            finish();
        });

        btnCancel.setOnClickListener(v -> {
            setResult(RESULT_CANCELED);
            finish();
        });
    }
}