package com.example.plantreningowy;

import androidx.appcompat.app.AppCompatActivity;

import android.content.Intent;
import android.os.Bundle;
import android.widget.*;

public class MainActivity extends AppCompatActivity {

    public static final String EXTRA_NAME = "extra_name";
    public static final String EXTRA_TYPE = "extra_type";
    public static final String EXTRA_INTENSE = "extra_intense";

    private EditText editName;
    private Spinner spinnerType;
    private CheckBox checkIntense;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);

        editName = findViewById(R.id.editName);
        spinnerType = findViewById(R.id.spinnerType);
        checkIntense = findViewById(R.id.checkIntense);

        String[] types = {"Siłowy", "Cardio", "Stretching","Pilates","Wytrzymałościowy"};
        ArrayAdapter<String> adapter = new ArrayAdapter<>(
                this,
                android.R.layout.simple_spinner_item,
                types
        );
        adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        spinnerType.setAdapter(adapter);

        Button btnNext = findViewById(R.id.btnNext);

        btnNext.setOnClickListener(v -> goToSummary());
    }

    private void goToSummary() {
        String name = editName.getText().toString();

        if (name.isEmpty()) {
            editName.setError("Podaj nazwę treningu");
            return;
        }

        String type = spinnerType.getSelectedItem().toString();
        boolean intense = checkIntense.isChecked();

        Intent intent = new Intent(this, SummaryActivity.class);
        intent.putExtra(EXTRA_NAME, name);
        intent.putExtra(EXTRA_TYPE, type);
        intent.putExtra(EXTRA_INTENSE, intense);

        startActivityForResult(intent, 1);
    }

    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);

        if (requestCode == 1) {
            if (resultCode == RESULT_OK) {
                Toast.makeText(this, "Zapisano plan treningu", Toast.LENGTH_SHORT).show();
            } else {
                Toast.makeText(this, "Anulowano", Toast.LENGTH_SHORT).show();
            }
        }
    }
}