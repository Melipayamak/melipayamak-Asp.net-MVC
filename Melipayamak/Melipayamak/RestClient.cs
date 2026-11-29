using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Melipayamak
{
    public class RestClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _username, _password;
        private readonly bool _ownsHttpClient;

        private static readonly string SEND_EP = "https://rest.payamak-panel.com/api/SendSMS/";
        private static readonly string SMART_EP = "https://rest.payamak-panel.com/api/SmartSMS/";
        private static readonly string SHARED_EP = "https://rest.payamak-panel.com/api/ShareService/";
        private static readonly string VOICE_EP = "https://rest.payamak-panel.com/api/Voice/";

        public RestClient(string username, string password)
            : this(username, password, new HttpClient(), true)
        {
        }

        public RestClient(string username, string password, HttpClient httpClient)
            : this(username, password, httpClient, false)
        {
        }

        private RestClient(string username, string password, HttpClient httpClient, bool ownsHttpClient)
        {
            _username = username ?? throw new ArgumentNullException("username");
            _password = password ?? throw new ArgumentNullException("password");
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _ownsHttpClient = ownsHttpClient;

            if (string.IsNullOrWhiteSpace(_username))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(_password))
                throw new ArgumentException("Password is required.");
        }


        private async Task<T> PostAsync<T>(string baseAddress, string func, Dictionary<string, object> payload,
            CancellationToken cancellationToken)
        {
            var url = baseAddress.TrimEnd('/') + "/" + func;

            var requestPayload = new Dictionary<string, object>(payload)
            {
                ["username"] = _username,
                ["password"] = _password
            };

            var json = System.Text.Json.JsonSerializer.Serialize(requestPayload);

            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            using (var response = await _httpClient.PostAsync(
                url,
                content,
                cancellationToken).ConfigureAwait(false))
            {
                var responseBody = await response.Content.ReadAsStringAsync()
                    .ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                // Support APIs with different data models so that consumer can deserialize itself
                if (typeof(T) == typeof(string))
                    return (T)(object)responseBody;

                return System.Text.Json.JsonSerializer.Deserialize<T>(responseBody)
                    ?? throw new InvalidOperationException("API response deserialization returned null."); ;
            }
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
                _httpClient.Dispose();
        }



        public Task<RestResponse> SendSMSAsync(string to, string from, string text, bool isflash = false,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["from"] = from,
                ["text"] = text,
                ["isflash"] = isflash
            };

            return PostAsync<RestResponse>(SEND_EP, "SendSMS", payload, cancellationToken);
        }


        public RestResponse SendSMS(string to, string from, string text, bool isflash = false)
        {
            return SendSMSAsync(to, from, text, isflash)
                .GetAwaiter()
                .GetResult();
        }




        public Task<RestResponse> GetCreditAsync(
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object> { };

            return PostAsync<RestResponse>(SEND_EP, "GetCredit", payload, cancellationToken);
        }


        public RestResponse GetCredit()
        {
            return GetCreditAsync()
                .GetAwaiter()
                .GetResult();
        }




        public Task<RestResponse> SendOtpAsync(string to, string from, string code,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object> { 
                ["to"] = to,
                ["from"] = from,
                ["code"] = code
            };

            return PostAsync<RestResponse>(SEND_EP, "SendOTP", payload, cancellationToken);
        }

        
        public RestResponse SendOtp(string to, string from, string code)
        {
            return SendOtpAsync(to, from, code)
                .GetAwaiter()
                .GetResult();
        }

        

        public Task<string> SendMultipleSmsAsync(
            string from, string[] to, string[] text,
            CancellationToken cancellationToken = default)
        {
            // sample data validation for invoker
            if (to.Length != text.Length)
                throw new ArgumentException(
                    "The number of recipients must match the number of texts.");

            var payload = new Dictionary<string, object>
            {
                ["from"] = from,
                ["to"] = to,
                ["text"] = text
            };

            return PostAsync<string>(SEND_EP, "SendMultipleSMS", payload, cancellationToken);
        }


        public string SendMultipleSms(string from, string[] to, string[] text)
        {
            return SendMultipleSmsAsync(from, to, text)
                .GetAwaiter()
                .GetResult();
        }





        public Task<RestResponse> SendScheduleAsync(string to, string from, string text, DateTime scheduleDate, int period,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["from"] = from,
                ["text"] = text,
                ["scheduleDate"] = scheduleDate,
                ["period"] = period
            };

            return PostAsync<RestResponse>(SEND_EP, "SendSchedule", payload, cancellationToken);
        }


        public RestResponse SendSchedule(string to, string from, string text, DateTime scheduleDate, int period)
        {
            return SendScheduleAsync(to, from, text, scheduleDate, period)
                .GetAwaiter()
                .GetResult();
        }





        public Task<string> GetScheduleAsync(int scheduleId,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["scheduleId"] = scheduleId
            };

            return PostAsync<string>(SEND_EP, "GetSchedule", payload, cancellationToken);
        }


        public string GetSchedule(int scheduleId)
        {
            return GetScheduleAsync(scheduleId)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> GetDeliveriesAsync(string recID,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["recID"] = recID
            };

            return PostAsync<RestResponse>(SEND_EP, "GetDeliveries", payload, cancellationToken);
        }


        public RestResponse GetDeliveries(string recID)
        {
            return GetDeliveriesAsync(recID)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> GetNewDeliveriesAsync(string[] recIDs,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["recID"] = recIDs
            };

            return PostAsync<RestResponse>(SEND_EP, "GetNewDeliveries", payload, cancellationToken);
        }


        public RestResponse GetNewDeliveries(string[] recIDs)
        {
            return GetNewDeliveriesAsync(recIDs)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> GetDeliveries2Async(string recID,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["recID"] = recID
            };

            return PostAsync<RestResponse>(SEND_EP, "GetDeliveries2", payload, cancellationToken);
        }


        public RestResponse GetDeliveries2(string recID)
        {
            return GetDeliveries2Async(recID)
                .GetAwaiter()
                .GetResult();
        }
        





        public Task<string> GetMessagesAsync(int location, string from, int index, int count,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["location"] = location,
                ["from"] = from,
                ["index"] = index,
                ["count"] = count
            };

            return PostAsync<string>(SEND_EP, "GetMessages", payload, cancellationToken);
        }


        public string GetMessages(int location, string from, int index, int count)
        {
            return GetMessagesAsync(location, from, index, count)
                .GetAwaiter()
                .GetResult();
        }





        public Task<RestResponse> GetInboxCountAsync(bool isRead,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["isRead"] = isRead
            };

            return PostAsync<RestResponse>(SEND_EP, "GetInboxCount", payload, cancellationToken);
        }


        public RestResponse GetInboxCount(bool isRead)
        {
            return GetInboxCountAsync(isRead)
                .GetAwaiter()
                .GetResult();
        }






        public Task<string> GetUserNumbersAsync(
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object> { };

            return PostAsync<string>(SEND_EP, "GetUserNumbers", payload, cancellationToken);
        }


        public string GetUserNumbers()
        {
            return GetUserNumbersAsync()
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> GetCredit2Async(
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object> { };

            return PostAsync<RestResponse>(SEND_EP, "GetCredit2", payload, cancellationToken);
        }


        public RestResponse GetCredit2()
        {
            return GetCredit2Async()
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> GetBasePriceAsync(
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object> { };

            return PostAsync<RestResponse>(SEND_EP, "GetBasePrice", payload, cancellationToken);
        }


        public RestResponse GetBasePrice()
        {
            return GetBasePriceAsync()
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> GetSmsPriceAsync(int irancellCount, int mciCount, string from, string text,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["text"] = text,
                ["from"] = from,
                ["irancellCount"] = irancellCount,
                ["mciCount"] = mciCount
            };

            return PostAsync<RestResponse>(SEND_EP, "GetSmsPrice", payload, cancellationToken);
        }


        public RestResponse GetSmsPrice(int irancellCount, int mciCount, string from, string text)
        {
            return GetSmsPriceAsync(irancellCount, mciCount, from, text)
                .GetAwaiter()
                .GetResult();
        }





        public Task<RestResponse> BaseServiceNumberAsync(string to, string text, int bodyId,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["text"] = text,
                ["bodyId"] = bodyId
            };

            return PostAsync<RestResponse>(SEND_EP, "BaseServiceNumber", payload, cancellationToken);
        }


        public RestResponse BaseServiceNumber(string to, string text, int bodyId)
        {
            return BaseServiceNumberAsync(to, text, bodyId)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> BaseServiceNumberScheduleAsync(string to, string text, int bodyId, DateTime scheduleDate,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["text"] = text,
                ["to"] = to,
                ["bodyId"] = bodyId,
                ["scheduleDate"] = scheduleDate
            };

            return PostAsync<RestResponse>(SEND_EP, "BaseServiceNumberSchedule", payload, cancellationToken);
        }


        public RestResponse BaseServiceNumberSchedule(string to, string text, int bodyId, DateTime scheduleDate)
        {
            return BaseServiceNumberScheduleAsync(to, text, bodyId, scheduleDate)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> SendSmartSmsAsync(string to, string from, string text, string fromSupportOne, string fromSupportTwo,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["from"] = from,
                ["text"] = text,
                ["fromSupportOne"] = fromSupportOne,
                ["fromSupportTwo"] = fromSupportTwo
            };

            return PostAsync<RestResponse>(SMART_EP, "Send", payload, cancellationToken);
        }


        public RestResponse SendSmartSms(string to, string from, string text, string fromSupportOne, string fromSupportTwo)
        {
            return SendSmartSmsAsync(to, from, text, fromSupportOne, fromSupportTwo)
                .GetAwaiter()
                .GetResult();
        }






        public Task<string> SendMultipleSmartSmsAsync(string[] to, string from, string[] text, string fromSupportOne, string fromSupportTwo,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["from"] = from,
                ["text"] = text,
                ["fromSupportOne"] = fromSupportOne,
                ["fromSupportTwo"] = fromSupportTwo
            };

            return PostAsync<string>(SMART_EP, "SendMultiple", payload, cancellationToken);
        }


        public string SendMultipleSmartSms(string[] to, string from, string[] text, string fromSupportOne, string fromSupportTwo)
        {
            return SendMultipleSmartSmsAsync(to, from, text, fromSupportOne, fromSupportTwo)
                .GetAwaiter()
                .GetResult();
        }





        public Task<RestResponse> GetDeliveries2SmartSmsAsync(int id,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["Id"] = id
            };

            return PostAsync<RestResponse>(SMART_EP, "GetDeliveries2", payload, cancellationToken);
        }


        public RestResponse GetDeliveries2SmartSms(int id)
        {
            return GetDeliveries2SmartSmsAsync(id)
                .GetAwaiter()
                .GetResult();
        }





        public Task<RestResponse> GetDeliveriesSmartSmsAsync(int[] ids,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["Ids"] = ids
            };

            return PostAsync<RestResponse>(SMART_EP, "GetDeliveries", payload, cancellationToken);
        }


        public RestResponse GetDeliveriesSmartSms(int[] ids)
        {
            return GetDeliveriesSmartSmsAsync(ids)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> AddBodyAsync(string title, string body,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["title"] = title,
                ["body"] = body
            };

            return PostAsync<RestResponse>(SHARED_EP, "AddBody", payload, cancellationToken);
        }


        public RestResponse AddBody(string title, string body)
        {
            return AddBodyAsync(title, body)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> EditBodyAsync(int bodyId, string title, string body,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["bodyId"] = bodyId,
                ["title"] = title,
                ["body"] = body
            };

            return PostAsync<RestResponse>(SHARED_EP, "EditBody", payload, cancellationToken);
        }


        public RestResponse EditBody(int bodyId, string title, string body)
        {
            return EditBodyAsync(bodyId, title, body)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> DeleteBodyAsync(int bodyId,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["bodyId"] = bodyId
            };

            return PostAsync<RestResponse>(SHARED_EP, "DeleteBody", payload, cancellationToken);
        }


        public RestResponse DeleteBody(int bodyId)
        {
            return DeleteBodyAsync(bodyId)
                .GetAwaiter()
                .GetResult();
        }





        public Task<string> GetBodiesAsync(string keyword, int status,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["keyword"] = keyword,
                ["status"] = status
            };

            return PostAsync<string>(SHARED_EP, "GetBodies", payload, cancellationToken);
        }


        public string GetBodies(string keyword, int status)
        {
            return GetBodiesAsync(keyword, status)
                .GetAwaiter()
                .GetResult();
        }





        public Task<RestResponse> SendSpeechTextAsync(string to, string text,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["text"] = text
            };

            return PostAsync<RestResponse>(VOICE_EP, "SendSpeechText", payload, cancellationToken);
        }


        public RestResponse SendSpeechText(string to, string text)
        {
            return SendSpeechTextAsync(to, text)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> SendVoiceOtpAsync(string to, string code,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["code"] = code
            };

            return PostAsync<RestResponse>(VOICE_EP, "SendVoiceOtp", payload, cancellationToken);
        }


        public RestResponse SendVoiceOtp(string to, string code)
        {
            return SendVoiceOtpAsync(to, code)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> SendSMSWithSpeechTextAsync(string to, string from, string smsBody, string speechBody,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["to"] = to,
                ["from"] = from,
                ["smsBody"] = smsBody,
                ["speechBody"] = speechBody
            };

            return PostAsync<RestResponse>(VOICE_EP, "SendSMSWithSpeechText", payload, cancellationToken);
        }


        public RestResponse SendSMSWithSpeechText(string to, string from, string smsBody, string speechBody)
        {
            return SendSMSWithSpeechTextAsync(to, from, smsBody, speechBody)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> SendSMSWithSpeechTextBySchduleDateAsync(string to, string from, string smsBody, string speechBody, DateTime scheduleDate,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                 ["to"] = to,
                ["from"] = from,
                ["smsBody"] = smsBody,
                ["speechBody"] = speechBody,
                ["scheduleDate"] = scheduleDate
            };

            return PostAsync<RestResponse>(VOICE_EP, "SendSMSWithSpeechTextBySchduleDate", payload, cancellationToken);
        }


        public RestResponse SendSMSWithSpeechTextBySchduleDate(string to, string from, string smsBody, string speechBody, DateTime scheduleDate)
        {
            return SendSMSWithSpeechTextBySchduleDateAsync(to, from, smsBody, speechBody, scheduleDate)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> GetSendSpeechTextStatusAsync(string recId,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["recId"] = recId
            };

            return PostAsync<RestResponse>(VOICE_EP, "GetSendSpeechTextStatus", payload, cancellationToken);
        }


        public RestResponse GetSendSpeechTextStatus(string recId)
        {
            return GetSendSpeechTextStatusAsync(recId)
                .GetAwaiter()
                .GetResult();
        }





        public Task<string> GetSendSpeechTextStatusesAsync(string[] recIds,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["recIds"] = recIds
            };

            return PostAsync<string>(VOICE_EP, "GetSendSpeechTextStatuses", payload, cancellationToken);
        }


        public string GetSendSpeechTextStatuses(string[] recIds)
        {
            return GetSendSpeechTextStatusesAsync(recIds)
                .GetAwaiter()
                .GetResult();
        }






        public Task<string> GetSendSMSWithSpeechTextStatusAsync(string recId,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["recId"] = recId
            };

            return PostAsync<string>(VOICE_EP, "GetSendSMSWithSpeechTextStatus", payload, cancellationToken);
        }


        public string GetSendSMSWithSpeechTextStatus(string recId)
        {
            return GetSendSMSWithSpeechTextStatusAsync(recId)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> SendBulkSpeechTextAsync(string title, string body, string receivers, DateTime DateToSend, int RepeatCount,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["title"] = title,
                ["body"] = body,
                ["receivers"] = receivers,
                ["DateToSend"] = DateToSend,
                ["RepeatCount"] = RepeatCount
            };

            return PostAsync<RestResponse>(VOICE_EP, "SendBulkSpeechText", payload, cancellationToken);
        }


        public RestResponse SendBulkSpeechText(string title, string body, string receivers, DateTime DateToSend, int RepeatCount)
        {
            return SendBulkSpeechTextAsync(title, body, receivers, DateToSend, RepeatCount)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> SendBulkVoiceSMSAsync(string title, int voiceFileId, string receivers, DateTime DateToSend, int repeatCount,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["title"] = title,
                ["voiceFileId"] = voiceFileId,
                ["receivers"] = receivers,
                ["DateToSend"] = DateToSend,
                ["repeatCount"] = repeatCount
            };

            return PostAsync<RestResponse>(VOICE_EP, "SendBulkVoiceSMS", payload, cancellationToken);
        }


        public RestResponse SendBulkVoiceSMS(string title, int voiceFileId, string receivers, DateTime DateToSend, int repeatCount)
        {
            return SendBulkVoiceSMSAsync(title, voiceFileId, receivers, DateToSend, repeatCount)
                .GetAwaiter()
                .GetResult();
        }






        public Task<RestResponse> UploadVoiceFileAsync(string title, string base64StringFile,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["title"] = title,
                ["base64StringFile"] = base64StringFile
            };

            return PostAsync<RestResponse>(VOICE_EP, "UploadVoiceFile", payload, cancellationToken);
        }


        public RestResponse UploadVoiceFile(string title, string base64StringFile)
        {
            return UploadVoiceFileAsync(title, base64StringFile)
                .GetAwaiter()
                .GetResult();
        }





        public Task<RestResponse> UploadVoiceFileByteAsync(string title, string file,
            CancellationToken cancellationToken = default)
        {
            var payload = new Dictionary<string, object>
            {
                ["title"] = title,
                ["file"] = file
            };

            return PostAsync<RestResponse>(VOICE_EP, "UploadVoiceFileByte", payload, cancellationToken);
        }


        public RestResponse UploadVoiceFileByte(string title, string file)
        {
            return UploadVoiceFileByteAsync(title, file)
                .GetAwaiter()
                .GetResult();
        }

    }
}
