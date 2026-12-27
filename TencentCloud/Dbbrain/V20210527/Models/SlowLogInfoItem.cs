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

    public class SlowLogInfoItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>慢日志记录时间，当product=mysql时，如果数据库版本&lt;=8.0.14 记录的是慢sql完成时间，否则记录的是开始执行时间，格式: &quot;yyyy-MM-dd HH:mm:ss&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public string Timestamp{ get; set; }

        /// <summary>
        /// <p>sql语句</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlText")]
        public string SqlText{ get; set; }

        /// <summary>
        /// <p>数据库</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Database")]
        public string Database{ get; set; }

        /// <summary>
        /// <p>User来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>IP来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserHost")]
        public string UserHost{ get; set; }

        /// <summary>
        /// <p>执行时间,单位秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTime")]
        public float? QueryTime{ get; set; }

        /// <summary>
        /// <p>锁时间,单位秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTime")]
        public float? LockTime{ get; set; }

        /// <summary>
        /// <p>扫描行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowsExamined")]
        public long? RowsExamined{ get; set; }

        /// <summary>
        /// <p>返回行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowsSent")]
        public long? RowsSent{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientAppName")]
        public string ClientAppName{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientHostName")]
        public string ClientHostName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "SqlText", this.SqlText);
            this.SetParamSimple(map, prefix + "Database", this.Database);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "UserHost", this.UserHost);
            this.SetParamSimple(map, prefix + "QueryTime", this.QueryTime);
            this.SetParamSimple(map, prefix + "LockTime", this.LockTime);
            this.SetParamSimple(map, prefix + "RowsExamined", this.RowsExamined);
            this.SetParamSimple(map, prefix + "RowsSent", this.RowsSent);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ClientAppName", this.ClientAppName);
            this.SetParamSimple(map, prefix + "ClientHostName", this.ClientHostName);
        }
    }
}

