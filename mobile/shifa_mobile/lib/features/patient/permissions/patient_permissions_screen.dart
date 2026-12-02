import 'package:flutter/material.dart';

class PatientPermissionsScreen extends StatelessWidget {
  const PatientPermissionsScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Medical Records')),
      body: const Center(child: Text('Medical Records')),
    );
  }
}
