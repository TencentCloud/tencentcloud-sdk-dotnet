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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class LoginEventRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>账号名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginName")]
        public string LoginName{ get; set; }

        /// <summary>
        /// <p>事件代码：LGIS-登录成功 / LGIF-登录失败 / LGO-登出</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionId")]
        public string ActionId{ get; set; }

        /// <summary>
        /// <p>事件代码的可读描述，如 LOGIN SUCCEEDED / LOGIN FAILED / LOGOUT</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionIdDesc")]
        public string ActionIdDesc{ get; set; }

        /// <summary>
        /// <p>事件发生时间（UTC，格式 YYYY-MM-DD HH:mm:ss.fff）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTimeUtc")]
        public string EventTimeUtc{ get; set; }

        /// <summary>
        /// <p>事件发生时间（北京时间，格式 YYYY-MM-DD HH:mm:ss.fff）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTimeLocal")]
        public string EventTimeLocal{ get; set; }

        /// <summary>
        /// <p>SQL Server 会话 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public long? SessionId{ get; set; }

        /// <summary>
        /// <p>客户端主机名（SQL Server 2014 版本可能为空）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// <p>客户端来源 IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIp")]
        public string ClientIp{ get; set; }

        /// <summary>
        /// <p>客户端应用名（SQL Server 2014 版本可能为空）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// <p>是否成功：1-成功，0-失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Succeeded")]
        public long? Succeeded{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LoginName", this.LoginName);
            this.SetParamSimple(map, prefix + "ActionId", this.ActionId);
            this.SetParamSimple(map, prefix + "ActionIdDesc", this.ActionIdDesc);
            this.SetParamSimple(map, prefix + "EventTimeUtc", this.EventTimeUtc);
            this.SetParamSimple(map, prefix + "EventTimeLocal", this.EventTimeLocal);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "ClientIp", this.ClientIp);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "Succeeded", this.Succeeded);
        }
    }
}

