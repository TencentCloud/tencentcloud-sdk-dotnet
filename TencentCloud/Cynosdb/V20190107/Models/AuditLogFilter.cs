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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class AuditLogFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>客户端地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string[] Host{ get; set; }

        /// <summary>
        /// <p>用户名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string[] User{ get; set; }

        /// <summary>
        /// <p>数据库名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBName")]
        public string[] DBName{ get; set; }

        /// <summary>
        /// <p>表名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string[] TableName{ get; set; }

        /// <summary>
        /// <p>审计策略名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string[] PolicyName{ get; set; }

        /// <summary>
        /// <p>SQL 语句。支持模糊匹配。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sql")]
        public string Sql{ get; set; }

        /// <summary>
        /// <p>SQL 类型。目前支持：&quot;SELECT&quot;, &quot;INSERT&quot;, &quot;UPDATE&quot;, &quot;DELETE&quot;, &quot;CREATE&quot;, &quot;DROP&quot;, &quot;ALTER&quot;, &quot;SET&quot;, &quot;REPLACE&quot;, &quot;EXECUTE&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlType")]
        public string SqlType{ get; set; }

        /// <summary>
        /// <p>执行时间。单位为：ms。表示筛选执行时间大于该值的审计日志。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecTime")]
        public long? ExecTime{ get; set; }

        /// <summary>
        /// <p>影响行数。表示筛选影响行数大于该值的审计日志。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectRows")]
        public long? AffectRows{ get; set; }

        /// <summary>
        /// <p>SQL 类型。支持多个类型同时查询。目前支持：&quot;SELECT&quot;, &quot;INSERT&quot;, &quot;UPDATE&quot;, &quot;DELETE&quot;, &quot;CREATE&quot;, &quot;DROP&quot;, &quot;ALTER&quot;, &quot;SET&quot;, &quot;REPLACE&quot;, &quot;EXECUTE&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlTypes")]
        public string[] SqlTypes{ get; set; }

        /// <summary>
        /// <p>SQL 语句。支持传递多个sql语句。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sqls")]
        public string[] Sqls{ get; set; }

        /// <summary>
        /// <p>返回行数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SentRows")]
        public ulong? SentRows{ get; set; }

        /// <summary>
        /// <p>线程ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreadId")]
        public string[] ThreadId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Host.", this.Host);
            this.SetParamArraySimple(map, prefix + "User.", this.User);
            this.SetParamArraySimple(map, prefix + "DBName.", this.DBName);
            this.SetParamArraySimple(map, prefix + "TableName.", this.TableName);
            this.SetParamArraySimple(map, prefix + "PolicyName.", this.PolicyName);
            this.SetParamSimple(map, prefix + "Sql", this.Sql);
            this.SetParamSimple(map, prefix + "SqlType", this.SqlType);
            this.SetParamSimple(map, prefix + "ExecTime", this.ExecTime);
            this.SetParamSimple(map, prefix + "AffectRows", this.AffectRows);
            this.SetParamArraySimple(map, prefix + "SqlTypes.", this.SqlTypes);
            this.SetParamArraySimple(map, prefix + "Sqls.", this.Sqls);
            this.SetParamSimple(map, prefix + "SentRows", this.SentRows);
            this.SetParamArraySimple(map, prefix + "ThreadId.", this.ThreadId);
        }
    }
}

