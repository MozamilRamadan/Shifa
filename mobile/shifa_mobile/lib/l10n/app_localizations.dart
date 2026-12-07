import 'dart:async';

import 'package:flutter/foundation.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:intl/intl.dart' as intl;

import 'app_localizations_ar.dart';
import 'app_localizations_en.dart';

// ignore_for_file: type=lint

/// Callers can lookup localized strings with an instance of AppLocalizations
/// returned by `AppLocalizations.of(context)`.
///
/// Applications need to include `AppLocalizations.delegate()` in their app's
/// `localizationDelegates` list, and the locales they support in the app's
/// `supportedLocales` list. For example:
///
/// ```dart
/// import 'l10n/app_localizations.dart';
///
/// return MaterialApp(
///   localizationsDelegates: AppLocalizations.localizationsDelegates,
///   supportedLocales: AppLocalizations.supportedLocales,
///   home: MyApplicationHome(),
/// );
/// ```
///
/// ## Update pubspec.yaml
///
/// Please make sure to update your pubspec.yaml to include the following
/// packages:
///
/// ```yaml
/// dependencies:
///   # Internationalization support.
///   flutter_localizations:
///     sdk: flutter
///   intl: any # Use the pinned version from flutter_localizations
///
///   # Rest of dependencies
/// ```
///
/// ## iOS Applications
///
/// iOS applications define key application metadata, including supported
/// locales, in an Info.plist file that is built into the application bundle.
/// To configure the locales supported by your app, you’ll need to edit this
/// file.
///
/// First, open your project’s ios/Runner.xcworkspace Xcode workspace file.
/// Then, in the Project Navigator, open the Info.plist file under the Runner
/// project’s Runner folder.
///
/// Next, select the Information Property List item, select Add Item from the
/// Editor menu, then select Localizations from the pop-up menu.
///
/// Select and expand the newly-created Localizations item then, for each
/// locale your application supports, add a new item and select the locale
/// you wish to add from the pop-up menu in the Value field. This list should
/// be consistent with the languages listed in the AppLocalizations.supportedLocales
/// property.
abstract class AppLocalizations {
  AppLocalizations(String locale)
    : localeName = intl.Intl.canonicalizedLocale(locale.toString());

  final String localeName;

  static AppLocalizations? of(BuildContext context) {
    return Localizations.of<AppLocalizations>(context, AppLocalizations);
  }

  static const LocalizationsDelegate<AppLocalizations> delegate =
      _AppLocalizationsDelegate();

  /// A list of this localizations delegate along with the default localizations
  /// delegates.
  ///
  /// Returns a list of localizations delegates containing this delegate along with
  /// GlobalMaterialLocalizations.delegate, GlobalCupertinoLocalizations.delegate,
  /// and GlobalWidgetsLocalizations.delegate.
  ///
  /// Additional delegates can be added by appending to this list in
  /// MaterialApp. This list does not have to be used at all if a custom list
  /// of delegates is preferred or required.
  static const List<LocalizationsDelegate<dynamic>> localizationsDelegates =
      <LocalizationsDelegate<dynamic>>[
        delegate,
        GlobalMaterialLocalizations.delegate,
        GlobalCupertinoLocalizations.delegate,
        GlobalWidgetsLocalizations.delegate,
      ];

  /// A list of this localizations delegate's supported locales.
  static const List<Locale> supportedLocales = <Locale>[
    Locale('ar'),
    Locale('en'),
  ];

  /// No description provided for @appTitle.
  ///
  /// In en, this message translates to:
  /// **'Shifa'**
  String get appTitle;

  /// No description provided for @welcome.
  ///
  /// In en, this message translates to:
  /// **'Welcome'**
  String get welcome;

  /// No description provided for @login.
  ///
  /// In en, this message translates to:
  /// **'Login'**
  String get login;

  /// No description provided for @language.
  ///
  /// In en, this message translates to:
  /// **'Language'**
  String get language;

  /// No description provided for @english.
  ///
  /// In en, this message translates to:
  /// **'English'**
  String get english;

  /// No description provided for @arabic.
  ///
  /// In en, this message translates to:
  /// **'Arabic'**
  String get arabic;

  /// No description provided for @selectLanguage.
  ///
  /// In en, this message translates to:
  /// **'Select language'**
  String get selectLanguage;

  /// No description provided for @permissions.
  ///
  /// In en, this message translates to:
  /// **'Permissions'**
  String get permissions;

  /// No description provided for @requestPermission.
  ///
  /// In en, this message translates to:
  /// **'Request Access'**
  String get requestPermission;

  /// No description provided for @permissionStatus.
  ///
  /// In en, this message translates to:
  /// **'Permission Status'**
  String get permissionStatus;

  /// No description provided for @pending.
  ///
  /// In en, this message translates to:
  /// **'Pending'**
  String get pending;

  /// No description provided for @approved.
  ///
  /// In en, this message translates to:
  /// **'Approved'**
  String get approved;

  /// No description provided for @revoked.
  ///
  /// In en, this message translates to:
  /// **'Revoked'**
  String get revoked;

  /// No description provided for @noPermissions.
  ///
  /// In en, this message translates to:
  /// **'No permission requests found'**
  String get noPermissions;

  /// No description provided for @retry.
  ///
  /// In en, this message translates to:
  /// **'Retry'**
  String get retry;

  /// No description provided for @failedToLoadPermissions.
  ///
  /// In en, this message translates to:
  /// **'Failed to load permissions'**
  String get failedToLoadPermissions;

  /// No description provided for @permissionRequests.
  ///
  /// In en, this message translates to:
  /// **'Permission Requests'**
  String get permissionRequests;

  /// No description provided for @rejected.
  ///
  /// In en, this message translates to:
  /// **'Rejected'**
  String get rejected;

  /// No description provided for @doctorId.
  ///
  /// In en, this message translates to:
  /// **'Doctor ID'**
  String get doctorId;

  /// No description provided for @createdAt.
  ///
  /// In en, this message translates to:
  /// **'Requested At'**
  String get createdAt;

  /// No description provided for @expiresAt.
  ///
  /// In en, this message translates to:
  /// **'Expires At'**
  String get expiresAt;

  /// No description provided for @approve.
  ///
  /// In en, this message translates to:
  /// **'Approve'**
  String get approve;

  /// No description provided for @reject.
  ///
  /// In en, this message translates to:
  /// **'Reject'**
  String get reject;

  /// No description provided for @permissionApproved.
  ///
  /// In en, this message translates to:
  /// **'Permission approved successfully'**
  String get permissionApproved;

  /// No description provided for @permissionRejected.
  ///
  /// In en, this message translates to:
  /// **'Permission rejected successfully'**
  String get permissionRejected;

  /// No description provided for @revoke.
  ///
  /// In en, this message translates to:
  /// **'Revoke'**
  String get revoke;

  /// No description provided for @myPatients.
  ///
  /// In en, this message translates to:
  /// **'My Patients'**
  String get myPatients;

  /// No description provided for @failedToLoadPatients.
  ///
  /// In en, this message translates to:
  /// **'Failed to load patients'**
  String get failedToLoadPatients;

  /// No description provided for @noApprovedPatients.
  ///
  /// In en, this message translates to:
  /// **'No approved patients yet'**
  String get noApprovedPatients;

  /// No description provided for @previous.
  ///
  /// In en, this message translates to:
  /// **'Previous'**
  String get previous;

  /// No description provided for @next.
  ///
  /// In en, this message translates to:
  /// **'Next'**
  String get next;

  /// No description provided for @medicalRecords.
  ///
  /// In en, this message translates to:
  /// **'Medical Records'**
  String get medicalRecords;

  /// No description provided for @failedToLoadRecords.
  ///
  /// In en, this message translates to:
  /// **'Failed to load medical records'**
  String get failedToLoadRecords;

  /// No description provided for @noMedicalRecords.
  ///
  /// In en, this message translates to:
  /// **'No medical records found'**
  String get noMedicalRecords;

  /// No description provided for @diagnosis.
  ///
  /// In en, this message translates to:
  /// **'Diagnosis'**
  String get diagnosis;

  /// No description provided for @doctor.
  ///
  /// In en, this message translates to:
  /// **'Doctor'**
  String get doctor;

  /// No description provided for @recordDate.
  ///
  /// In en, this message translates to:
  /// **'Date'**
  String get recordDate;

  /// No description provided for @description.
  ///
  /// In en, this message translates to:
  /// **'Description'**
  String get description;

  /// No description provided for @treatment.
  ///
  /// In en, this message translates to:
  /// **'Treatment'**
  String get treatment;

  /// No description provided for @prescription.
  ///
  /// In en, this message translates to:
  /// **'Prescription'**
  String get prescription;

  /// No description provided for @attachments.
  ///
  /// In en, this message translates to:
  /// **'Attachments'**
  String get attachments;

  /// No description provided for @createMedicalRecord.
  ///
  /// In en, this message translates to:
  /// **'Create Medical Record'**
  String get createMedicalRecord;

  /// No description provided for @recordTitle.
  ///
  /// In en, this message translates to:
  /// **'Title'**
  String get recordTitle;

  /// No description provided for @createRecord.
  ///
  /// In en, this message translates to:
  /// **'Create Record'**
  String get createRecord;

  /// No description provided for @titleRequired.
  ///
  /// In en, this message translates to:
  /// **'Title is required'**
  String get titleRequired;

  /// No description provided for @diagnosisRequired.
  ///
  /// In en, this message translates to:
  /// **'Diagnosis is required'**
  String get diagnosisRequired;

  /// No description provided for @recordCreatedSuccessfully.
  ///
  /// In en, this message translates to:
  /// **'Medical record created successfully'**
  String get recordCreatedSuccessfully;

  /// No description provided for @failedToCreateRecord.
  ///
  /// In en, this message translates to:
  /// **'Failed to create medical record'**
  String get failedToCreateRecord;

  /// No description provided for @myAppointments.
  ///
  /// In en, this message translates to:
  /// **'My Appointments'**
  String get myAppointments;

  /// No description provided for @failedToLoadAppointments.
  ///
  /// In en, this message translates to:
  /// **'Failed to load appointments'**
  String get failedToLoadAppointments;

  /// No description provided for @noAppointments.
  ///
  /// In en, this message translates to:
  /// **'No appointments found'**
  String get noAppointments;

  /// No description provided for @confirmed.
  ///
  /// In en, this message translates to:
  /// **'Confirmed'**
  String get confirmed;

  /// No description provided for @completed.
  ///
  /// In en, this message translates to:
  /// **'Completed'**
  String get completed;

  /// No description provided for @cancelled.
  ///
  /// In en, this message translates to:
  /// **'Cancelled'**
  String get cancelled;

  /// No description provided for @noShow.
  ///
  /// In en, this message translates to:
  /// **'No Show'**
  String get noShow;

  /// No description provided for @cancelAppointmentTitle.
  ///
  /// In en, this message translates to:
  /// **'Cancel appointment?'**
  String get cancelAppointmentTitle;

  /// No description provided for @cancelAppointmentMessage.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to cancel this appointment?'**
  String get cancelAppointmentMessage;

  /// No description provided for @no.
  ///
  /// In en, this message translates to:
  /// **'No'**
  String get no;

  /// No description provided for @yesCancel.
  ///
  /// In en, this message translates to:
  /// **'Yes, cancel'**
  String get yesCancel;

  /// No description provided for @completeAppointmentTitle.
  ///
  /// In en, this message translates to:
  /// **'Complete appointment?'**
  String get completeAppointmentTitle;

  /// No description provided for @completeAppointmentMessage.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to mark this appointment as completed?'**
  String get completeAppointmentMessage;

  /// No description provided for @noShowTitle.
  ///
  /// In en, this message translates to:
  /// **'Mark as No Show?'**
  String get noShowTitle;

  /// No description provided for @noShowMessage.
  ///
  /// In en, this message translates to:
  /// **'Are you sure the patient did not attend?'**
  String get noShowMessage;

  /// No description provided for @yesComplete.
  ///
  /// In en, this message translates to:
  /// **'Yes, complete'**
  String get yesComplete;

  /// No description provided for @yesNoShow.
  ///
  /// In en, this message translates to:
  /// **'Yes, mark as no show'**
  String get yesNoShow;

  /// No description provided for @profile.
  ///
  /// In en, this message translates to:
  /// **'My Profile'**
  String get profile;

  /// No description provided for @firstName.
  ///
  /// In en, this message translates to:
  /// **'First Name'**
  String get firstName;

  /// No description provided for @lastName.
  ///
  /// In en, this message translates to:
  /// **'Last Name'**
  String get lastName;

  /// No description provided for @firstNameRequired.
  ///
  /// In en, this message translates to:
  /// **'First name is required'**
  String get firstNameRequired;

  /// No description provided for @lastNameRequired.
  ///
  /// In en, this message translates to:
  /// **'Last name is required'**
  String get lastNameRequired;

  /// No description provided for @saveChanges.
  ///
  /// In en, this message translates to:
  /// **'Save Changes'**
  String get saveChanges;

  /// No description provided for @profileUpdated.
  ///
  /// In en, this message translates to:
  /// **'Profile updated successfully'**
  String get profileUpdated;

  /// No description provided for @failedToLoadProfile.
  ///
  /// In en, this message translates to:
  /// **'Failed to load profile'**
  String get failedToLoadProfile;

  /// No description provided for @failedToUpdateProfile.
  ///
  /// In en, this message translates to:
  /// **'Failed to update profile'**
  String get failedToUpdateProfile;

  /// No description provided for @doctorPermissionsTitle.
  ///
  /// In en, this message translates to:
  /// **'Request Patient Access'**
  String get doctorPermissionsTitle;

  /// No description provided for @patientId.
  ///
  /// In en, this message translates to:
  /// **'Patient ID'**
  String get patientId;

  /// No description provided for @enterPatientId.
  ///
  /// In en, this message translates to:
  /// **'Enter patient ID'**
  String get enterPatientId;

  /// No description provided for @patientIdRequired.
  ///
  /// In en, this message translates to:
  /// **'Patient ID is required'**
  String get patientIdRequired;

  /// No description provided for @validPatientId.
  ///
  /// In en, this message translates to:
  /// **'Enter a valid Patient ID'**
  String get validPatientId;

  /// No description provided for @reasonOptional.
  ///
  /// In en, this message translates to:
  /// **'Reason (Optional)'**
  String get reasonOptional;

  /// No description provided for @sendRequest.
  ///
  /// In en, this message translates to:
  /// **'Send Request'**
  String get sendRequest;

  /// No description provided for @permissionRequestSent.
  ///
  /// In en, this message translates to:
  /// **'Permission request sent successfully'**
  String get permissionRequestSent;

  /// No description provided for @failedToSendPermissionRequest.
  ///
  /// In en, this message translates to:
  /// **'Failed to send request: {error}'**
  String failedToSendPermissionRequest(String error);

  /// No description provided for @permissionReason.
  ///
  /// In en, this message translates to:
  /// **'Request Reason'**
  String get permissionReason;

  /// No description provided for @noReasonProvided.
  ///
  /// In en, this message translates to:
  /// **'No reason provided'**
  String get noReasonProvided;

  /// No description provided for @patientIdLabel.
  ///
  /// In en, this message translates to:
  /// **'Patient ID'**
  String get patientIdLabel;

  /// No description provided for @changePassword.
  ///
  /// In en, this message translates to:
  /// **'Change Password'**
  String get changePassword;

  /// No description provided for @logout.
  ///
  /// In en, this message translates to:
  /// **'Logout'**
  String get logout;

  /// No description provided for @becomeDoctor.
  ///
  /// In en, this message translates to:
  /// **'Become a Doctor'**
  String get becomeDoctor;

  /// No description provided for @becomeDoctorSubtitle.
  ///
  /// In en, this message translates to:
  /// **'Apply for a doctor account and get verified.'**
  String get becomeDoctorSubtitle;

  /// No description provided for @doctorApplication.
  ///
  /// In en, this message translates to:
  /// **'Doctor Application'**
  String get doctorApplication;

  /// No description provided for @doctorApplicationDescription.
  ///
  /// In en, this message translates to:
  /// **'Complete the information below to apply for a doctor account. Your application will be reviewed by an administrator.'**
  String get doctorApplicationDescription;

  /// No description provided for @specialization.
  ///
  /// In en, this message translates to:
  /// **'Specialization'**
  String get specialization;

  /// No description provided for @specializationHint.
  ///
  /// In en, this message translates to:
  /// **'e.g. Cardiology'**
  String get specializationHint;

  /// No description provided for @specializationRequired.
  ///
  /// In en, this message translates to:
  /// **'Specialization is required'**
  String get specializationRequired;

  /// No description provided for @licenseNumber.
  ///
  /// In en, this message translates to:
  /// **'Medical License Number'**
  String get licenseNumber;

  /// No description provided for @licenseNumberHint.
  ///
  /// In en, this message translates to:
  /// **'Enter your license number'**
  String get licenseNumberHint;

  /// No description provided for @licenseNumberRequired.
  ///
  /// In en, this message translates to:
  /// **'License number is required'**
  String get licenseNumberRequired;

  /// No description provided for @qualification.
  ///
  /// In en, this message translates to:
  /// **'Qualification'**
  String get qualification;

  /// No description provided for @qualificationHint.
  ///
  /// In en, this message translates to:
  /// **'e.g. M.B.B.Ch'**
  String get qualificationHint;

  /// No description provided for @yearsOfExperience.
  ///
  /// In en, this message translates to:
  /// **'Years of Experience'**
  String get yearsOfExperience;

  /// No description provided for @yearsOfExperienceHint.
  ///
  /// In en, this message translates to:
  /// **'e.g. 5'**
  String get yearsOfExperienceHint;

  /// No description provided for @invalidExperience.
  ///
  /// In en, this message translates to:
  /// **'Enter a number between 0 and 70'**
  String get invalidExperience;

  /// No description provided for @clinicAddress.
  ///
  /// In en, this message translates to:
  /// **'Clinic Address'**
  String get clinicAddress;

  /// No description provided for @clinicAddressHint.
  ///
  /// In en, this message translates to:
  /// **'Enter your clinic address (optional)'**
  String get clinicAddressHint;

  /// No description provided for @submitApplication.
  ///
  /// In en, this message translates to:
  /// **'Submit Application'**
  String get submitApplication;

  /// No description provided for @applicationNote.
  ///
  /// In en, this message translates to:
  /// **'Your account will remain a patient account until an administrator approves your application.'**
  String get applicationNote;

  /// No description provided for @applicationSubmitted.
  ///
  /// In en, this message translates to:
  /// **'Application Submitted!'**
  String get applicationSubmitted;

  /// No description provided for @applicationSubmittedMessage.
  ///
  /// In en, this message translates to:
  /// **'Your doctor application has been submitted successfully. An administrator will review your information. You will receive doctor access after approval.'**
  String get applicationSubmittedMessage;

  /// No description provided for @backToProfile.
  ///
  /// In en, this message translates to:
  /// **'Back to Profile'**
  String get backToProfile;

  /// No description provided for @applicationFailed.
  ///
  /// In en, this message translates to:
  /// **'Failed to submit your application. Please try again.'**
  String get applicationFailed;

  /// No description provided for @applicationAlreadyExists.
  ///
  /// In en, this message translates to:
  /// **'A doctor profile or application already exists.'**
  String get applicationAlreadyExists;

  /// No description provided for @applicationInvalidData.
  ///
  /// In en, this message translates to:
  /// **'Please check your information and try again.'**
  String get applicationInvalidData;

  /// No description provided for @applicationUnauthorized.
  ///
  /// In en, this message translates to:
  /// **'You are not authorized to submit this application.'**
  String get applicationUnauthorized;

  /// No description provided for @requiredField.
  ///
  /// In en, this message translates to:
  /// **'This field is required'**
  String get requiredField;

  /// No description provided for @minimumTwoCharacters.
  ///
  /// In en, this message translates to:
  /// **'Must contain at least 2 characters'**
  String get minimumTwoCharacters;

  /// No description provided for @minimumThreeCharacters.
  ///
  /// In en, this message translates to:
  /// **'Enter at least 3 characters'**
  String get minimumThreeCharacters;

  /// No description provided for @doctorApplicationStatus.
  ///
  /// In en, this message translates to:
  /// **'Application Status'**
  String get doctorApplicationStatus;

  /// No description provided for @doctorApplicationPending.
  ///
  /// In en, this message translates to:
  /// **'Pending Review'**
  String get doctorApplicationPending;

  /// No description provided for @doctorApplicationPendingDescription.
  ///
  /// In en, this message translates to:
  /// **'Your application is being reviewed by an administrator. Please wait for the review to finish.'**
  String get doctorApplicationPendingDescription;

  /// No description provided for @doctorApplicationApproved.
  ///
  /// In en, this message translates to:
  /// **'Application Approved'**
  String get doctorApplicationApproved;

  /// No description provided for @doctorApplicationApprovedDescription.
  ///
  /// In en, this message translates to:
  /// **'Congratulations! Your doctor application has been approved.'**
  String get doctorApplicationApprovedDescription;

  /// No description provided for @doctorApplicationRejected.
  ///
  /// In en, this message translates to:
  /// **'Application Rejected'**
  String get doctorApplicationRejected;

  /// No description provided for @doctorApplicationRejectedDescription.
  ///
  /// In en, this message translates to:
  /// **'Unfortunately, your application was rejected. Please contact the administrator for more information.'**
  String get doctorApplicationRejectedDescription;

  /// No description provided for @doctorApplicationUnknown.
  ///
  /// In en, this message translates to:
  /// **'Unknown Status'**
  String get doctorApplicationUnknown;

  /// No description provided for @doctorApplicationUnknownDescription.
  ///
  /// In en, this message translates to:
  /// **'We could not determine your application status.'**
  String get doctorApplicationUnknownDescription;

  /// No description provided for @doctorApplicationDetails.
  ///
  /// In en, this message translates to:
  /// **'Application Details'**
  String get doctorApplicationDetails;

  /// No description provided for @refreshApplicationStatus.
  ///
  /// In en, this message translates to:
  /// **'Refresh Status'**
  String get refreshApplicationStatus;

  /// No description provided for @applicationStatusLoadFailed.
  ///
  /// In en, this message translates to:
  /// **'Failed to load your doctor application status. Please try again.'**
  String get applicationStatusLoadFailed;
}

class _AppLocalizationsDelegate
    extends LocalizationsDelegate<AppLocalizations> {
  const _AppLocalizationsDelegate();

  @override
  Future<AppLocalizations> load(Locale locale) {
    return SynchronousFuture<AppLocalizations>(lookupAppLocalizations(locale));
  }

  @override
  bool isSupported(Locale locale) =>
      <String>['ar', 'en'].contains(locale.languageCode);

  @override
  bool shouldReload(_AppLocalizationsDelegate old) => false;
}

AppLocalizations lookupAppLocalizations(Locale locale) {
  // Lookup logic when only language code is specified.
  switch (locale.languageCode) {
    case 'ar':
      return AppLocalizationsAr();
    case 'en':
      return AppLocalizationsEn();
  }

  throw FlutterError(
    'AppLocalizations.delegate failed to load unsupported locale "$locale". This is likely '
    'an issue with the localizations generation tool. Please file an issue '
    'on GitHub with a reproducible sample app and the gen-l10n configuration '
    'that was used.',
  );
}
