import 'package:flutter/material.dart';

class PatientDashboardScreen extends StatelessWidget {
  const PatientDashboardScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Shifa - Patient'),
      ),
      body: const Center(
        child: Text(
          'Patient Dashboard',
          style: TextStyle(fontSize: 24),
        ),
      ),
    );
  }
}