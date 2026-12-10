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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class ExecuteDatabaseStatementRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>平台托管 PostgreSQL 的库 ID，数据库必须处于 READY 状态。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseId")]
        public string DatabaseId{ get; set; }

        /// <summary>
        /// <p>仅支持 ADMIN，兼容历史小写 admin。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// <p>待执行 SQL，最长 10000 字符；控制台代执行，每条 15 秒、最多返回 200 行。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQL")]
        public string SQL{ get; set; }

        /// <summary>
        /// <p>绑定参数，JSON 数组字符串。使用时仅允许一条 SQL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public string Parameters{ get; set; }

        /// <summary>
        /// <p>工作空间 ID，必须属于当前账号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatabaseId", this.DatabaseId);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "SQL", this.SQL);
            this.SetParamSimple(map, prefix + "Parameters", this.Parameters);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
        }
    }
}

