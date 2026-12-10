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

namespace TencentCloud.Cloudaudit.V20190319.Models
{
    using System.Collections.Generic;

    public class Event : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 日志ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventId")]
        public string EventId{ get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTime")]
        public string EventTime{ get; set; }

        /// <summary>
        /// 日志详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAuditEvent")]
        public string CloudAuditEvent{ get; set; }

        /// <summary>
        /// 资源类型中文描述（此字段请按需使用，如果您是其他语言使用者，可以忽略该字段描述）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTypeCn")]
        public string ResourceTypeCn{ get; set; }

        /// <summary>
        /// 鉴权错误码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public long? ErrorCode{ get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventName")]
        public string EventName{ get; set; }

        /// <summary>
        /// 证书ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretId")]
        public string SecretId{ get; set; }

        /// <summary>
        /// 请求来源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventSource")]
        public string EventSource{ get; set; }

        /// <summary>
        /// 请求ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestID")]
        public string RequestID{ get; set; }

        /// <summary>
        /// 资源地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public string ResourceRegion{ get; set; }

        /// <summary>
        /// 主账号ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountID")]
        public long? AccountID{ get; set; }

        /// <summary>
        /// 源IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIPAddress")]
        public string SourceIPAddress{ get; set; }

        /// <summary>
        /// 事件名称中文描述（此字段请按需使用，如果您是其他语言使用者，可以忽略该字段描述）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventNameCn")]
        public string EventNameCn{ get; set; }

        /// <summary>
        /// 资源对
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public Resource Resources{ get; set; }

        /// <summary>
        /// 事件地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventRegion")]
        public string EventRegion{ get; set; }

        /// <summary>
        /// IP 归属地
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventId", this.EventId);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "EventTime", this.EventTime);
            this.SetParamSimple(map, prefix + "CloudAuditEvent", this.CloudAuditEvent);
            this.SetParamSimple(map, prefix + "ResourceTypeCn", this.ResourceTypeCn);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "EventName", this.EventName);
            this.SetParamSimple(map, prefix + "SecretId", this.SecretId);
            this.SetParamSimple(map, prefix + "EventSource", this.EventSource);
            this.SetParamSimple(map, prefix + "RequestID", this.RequestID);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "AccountID", this.AccountID);
            this.SetParamSimple(map, prefix + "SourceIPAddress", this.SourceIPAddress);
            this.SetParamSimple(map, prefix + "EventNameCn", this.EventNameCn);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "EventRegion", this.EventRegion);
            this.SetParamSimple(map, prefix + "Location", this.Location);
        }
    }
}

