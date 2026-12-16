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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class DescribeProcessListSqlServerParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>会话ID过滤条件。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public long? SessionId{ get; set; }

        /// <summary>
        /// <p>主机名过滤条件，模糊匹配。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// <p>登录名过滤条件。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginName")]
        public string LoginName{ get; set; }

        /// <summary>
        /// <p>数据库名过滤条件。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// <p>会话状态过滤条件，如 running / sleeping / suspended。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>命令类型过滤条件，支持 &quot;Not Sleep&quot; 表示非睡眠连接。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Command")]
        public string Command{ get; set; }

        /// <summary>
        /// <p>SQL 文本模糊过滤条件。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlText")]
        public string SqlText{ get; set; }

        /// <summary>
        /// <p>执行时长阈值（秒）过滤条件，仅返回执行时长不小于该值的会话。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public long? Time{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "LoginName", this.LoginName);
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Command", this.Command);
            this.SetParamSimple(map, prefix + "SqlText", this.SqlText);
            this.SetParamSimple(map, prefix + "Time", this.Time);
        }
    }
}

