// ignore: unused_import
import 'package:intl/intl.dart' as intl;

import 'app_localizations.dart';

// ignore_for_file: type=lint

/// The translations for English (`en`).
class AppLocalizationsEn extends AppLocalizations {
  AppLocalizationsEn([String locale = 'en']) : super(locale);

  @override
  String get appTitle => 'Shifa';

  @override
  String get welcome => 'Welcome';

  @override
  String get login => 'Login';

  @override
  String get language => 'Language';

  @override
  String get english => 'English';

  @override
  String get arabic => 'Arabic';

  @override
  String get selectLanguage => 'Select language';

  @override
  String get permissions => 'Permissions';

  @override
  String get requestPermission => 'Request Access';

  @override
  String get permissionStatus => 'Permission Status';

  @override
  String get pending => 'Pending';

  @override
  String get approved => 'Approved';

  @override
  String get revoked => 'Revoked';

  @override
  String get noPermissions => 'No permission requests found';

  @override
  String get retry => 'Retry';

  @override
  String get failedToLoadPermissions => 'Failed to load permissions';

  @override
  String get permissionRequests => 'Permission Requests';

  @override
  String get rejected => 'Rejected';

  @override
  String get doctorId => 'Doctor ID';

  @override
  String get createdAt => 'Requested At';

  @override
  String get expiresAt => 'Expires At';

  @override
  String get approve => 'Approve';

  @override
  String get reject => 'Reject';

  @override
  String get permissionApproved => 'Permission approved successfully';

  @override
  String get permissionRejected => 'Permission rejected successfully';

  @override
  String get revoke => 'Revoke';

  @override
  String get myPatients => 'My Patients';

  @override
  String get failedToLoadPatients => 'Failed to load patients';

  @override
  String get noApprovedPatients => 'No approved patients yet';

  @override
  String get previous => 'Previous';

  @override
  String get next => 'Next';

  @override
  String get medicalRecords => 'Medical Records';

  @override
  String get failedToLoadRecords => 'Failed to load medical records';

  @override
  String get noMedicalRecords => 'No medical records found';

  @override
  String get diagnosis => 'Diagnosis';

  @override
  String get doctor => 'Doctor';

  @override
  String get recordDate => 'Date';

  @override
  String get description => 'Description';

  @override
  String get treatment => 'Treatment';

  @override
  String get prescription => 'Prescription';

  @override
  String get attachments => 'Attachments';

  @override
  String get createMedicalRecord => 'Create Medical Record';

  @override
  String get recordTitle => 'Title';

  @override
  String get createRecord => 'Create Record';

  @override
  String get titleRequired => 'Title is required';

  @override
  String get diagnosisRequired => 'Diagnosis is required';

  @override
  String get recordCreatedSuccessfully => 'Medical record created successfully';

  @override
  String get failedToCreateRecord => 'Failed to create medical record';

  @override
  String get myAppointments => 'My Appointments';

  @override
  String get failedToLoadAppointments => 'Failed to load appointments';

  @override
  String get noAppointments => 'No appointments found';

  @override
  String get confirmed => 'Confirmed';

  @override
  String get completed => 'Completed';

  @override
  String get cancelled => 'Cancelled';

  @override
  String get noShow => 'No Show';

  @override
  String get cancelAppointmentTitle => 'Cancel appointment?';

  @override
  String get cancelAppointmentMessage =>
      'Are you sure you want to cancel this appointment?';

  @override
  String get no => 'No';

  @override
  String get yesCancel => 'Yes, cancel';

  @override
  String get completeAppointmentTitle => 'Complete appointment?';

  @override
  String get completeAppointmentMessage =>
      'Are you sure you want to mark this appointment as completed?';

  @override
  String get noShowTitle => 'Mark as No Show?';

  @override
  String get noShowMessage => 'Are you sure the patient did not attend?';

  @override
  String get yesComplete => 'Yes, complete';

  @override
  String get yesNoShow => 'Yes, mark as no show';

  @override
  String get profile => 'My Profile';

  @override
  String get firstName => 'First Name';

  @override
  String get lastName => 'Last Name';

  @override
  String get firstNameRequired => 'First name is required';

  @override
  String get lastNameRequired => 'Last name is required';

  @override
  String get saveChanges => 'Save Changes';

  @override
  String get profileUpdated => 'Profile updated successfully';

  @override
  String get failedToLoadProfile => 'Failed to load profile';

  @override
  String get failedToUpdateProfile => 'Failed to update profile';

  @override
  String get doctorPermissionsTitle => 'Request Patient Access';

  @override
  String get patientId => 'Patient ID';

  @override
  String get enterPatientId => 'Enter patient ID';

  @override
  String get patientIdRequired => 'Patient ID is required';

  @override
  String get validPatientId => 'Enter a valid Patient ID';

  @override
  String get reasonOptional => 'Reason (Optional)';

  @override
  String get sendRequest => 'Send Request';

  @override
  String get permissionRequestSent => 'Permission request sent successfully';

  @override
  String failedToSendPermissionRequest(String error) {
    return 'Failed to send request: $error';
  }

  @override
  String get permissionReason => 'Request Reason';

  @override
  String get noReasonProvided => 'No reason provided';

  @override
  String get patientIdLabel => 'Patient ID';

  @override
  String get changePassword => 'Change Password';

  @override
  String get logout => 'Logout';

  @override
  String get becomeDoctor => 'Become a Doctor';

  @override
  String get becomeDoctorSubtitle =>
      'Apply for a doctor account and get verified.';

  @override
  String get doctorApplication => 'Doctor Application';

  @override
  String get doctorApplicationDescription =>
      'Complete the information below to apply for a doctor account. Your application will be reviewed by an administrator.';

  @override
  String get specialization => 'Specialization';

  @override
  String get specializationHint => 'e.g. Cardiology';

  @override
  String get specializationRequired => 'Specialization is required';

  @override
  String get licenseNumber => 'Medical License Number';

  @override
  String get licenseNumberHint => 'Enter your license number';

  @override
  String get licenseNumberRequired => 'License number is required';

  @override
  String get qualification => 'Qualification';

  @override
  String get qualificationHint => 'e.g. M.B.B.Ch';

  @override
  String get yearsOfExperience => 'Years of Experience';

  @override
  String get yearsOfExperienceHint => 'e.g. 5';

  @override
  String get invalidExperience => 'Enter a number between 0 and 70';

  @override
  String get clinicAddress => 'Clinic Address';

  @override
  String get clinicAddressHint => 'Enter your clinic address (optional)';

  @override
  String get submitApplication => 'Submit Application';

  @override
  String get applicationNote =>
      'Your account will remain a patient account until an administrator approves your application.';

  @override
  String get applicationSubmitted => 'Application Submitted!';

  @override
  String get applicationSubmittedMessage =>
      'Your doctor application has been submitted successfully. An administrator will review your information. You will receive doctor access after approval.';

  @override
  String get backToProfile => 'Back to Profile';

  @override
  String get applicationFailed =>
      'Failed to submit your application. Please try again.';

  @override
  String get applicationAlreadyExists =>
      'A doctor profile or application already exists.';

  @override
  String get applicationInvalidData =>
      'Please check your information and try again.';

  @override
  String get applicationUnauthorized =>
      'You are not authorized to submit this application.';

  @override
  String get requiredField => 'This field is required';

  @override
  String get minimumTwoCharacters => 'Must contain at least 2 characters';

  @override
  String get minimumThreeCharacters => 'Enter at least 3 characters';

  @override
  String get doctorApplicationStatus => 'Application Status';

  @override
  String get doctorApplicationPending => 'Pending Review';

  @override
  String get doctorApplicationPendingDescription =>
      'Your application is being reviewed by an administrator. Please wait for the review to finish.';

  @override
  String get doctorApplicationApproved => 'Application Approved';

  @override
  String get doctorApplicationApprovedDescription =>
      'Congratulations! Your doctor application has been approved.';

  @override
  String get doctorApplicationRejected => 'Application Rejected';

  @override
  String get doctorApplicationRejectedDescription =>
      'Unfortunately, your application was rejected. Please contact the administrator for more information.';

  @override
  String get doctorApplicationUnknown => 'Unknown Status';

  @override
  String get doctorApplicationUnknownDescription =>
      'We could not determine your application status.';

  @override
  String get doctorApplicationDetails => 'Application Details';

  @override
  String get refreshApplicationStatus => 'Refresh Status';

  @override
  String get applicationStatusLoadFailed =>
      'Failed to load your doctor application status. Please try again.';
}
