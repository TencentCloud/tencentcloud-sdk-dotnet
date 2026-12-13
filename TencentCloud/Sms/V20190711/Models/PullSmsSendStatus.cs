/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Sms.V20190711.Models
{
    using System.Collections.Generic;

    public class PullSmsSendStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户实际接收到短信的时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserReceiveTime")]
        public string UserReceiveTime{ get; set; }

        /// <summary>
        /// <p>用户实际接收到短信的时间，UNIX 时间戳（单位：秒）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserReceiveUnixTime")]
        public ulong? UserReceiveUnixTime{ get; set; }

        /// <summary>
        /// <p>国家（或地区）码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NationCode")]
        public string NationCode{ get; set; }

        /// <summary>
        /// <p>手机号码,e.164标准，+[国家或地区码][手机号] ，示例如：+8618501234444， 其中前面有一个+号 ，86为国家码，18501234444为手机号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PurePhoneNumber")]
        public string PurePhoneNumber{ get; set; }

        /// <summary>
        /// <p>手机号码，普通格式，示例如：18501234444。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNumber")]
        public string PhoneNumber{ get; set; }

        /// <summary>
        /// <p>本次发送标识 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SerialNo")]
        public string SerialNo{ get; set; }

        /// <summary>
        /// <p>实际是否收到的短信接收状态，SUCCESS（下发成功）、FAIL（下发失败）。<br>注：仅当运营商有返回短信接收状态时回包中才会有状态数据。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportStatus")]
        public string ReportStatus{ get; set; }

        /// <summary>
        /// <p>用户接收短信状态描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>子错误码，描述失败具体原因</p><p>参数格式：515</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubError")]
        public string SubError{ get; set; }

        /// <summary>
        /// <p>子错误码对应的失败原因描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubErrorDesc")]
        public string SubErrorDesc{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserReceiveTime", this.UserReceiveTime);
            this.SetParamSimple(map, prefix + "UserReceiveUnixTime", this.UserReceiveUnixTime);
            this.SetParamSimple(map, prefix + "NationCode", this.NationCode);
            this.SetParamSimple(map, prefix + "PurePhoneNumber", this.PurePhoneNumber);
            this.SetParamSimple(map, prefix + "PhoneNumber", this.PhoneNumber);
            this.SetParamSimple(map, prefix + "SerialNo", this.SerialNo);
            this.SetParamSimple(map, prefix + "ReportStatus", this.ReportStatus);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "SubError", this.SubError);
            this.SetParamSimple(map, prefix + "SubErrorDesc", this.SubErrorDesc);
        }
    }
}

