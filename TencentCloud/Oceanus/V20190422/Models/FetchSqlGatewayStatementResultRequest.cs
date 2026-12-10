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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class FetchSqlGatewayStatementResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>Sql Gateway会话ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>sql的查询id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationHandleId")]
        public string OperationHandleId{ get; set; }

        /// <summary>
        /// <p>下一条结果的获取url，首次获取执行结果时可以为空，当获取下一批查询结果时需要传递</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultUri")]
        public string ResultUri{ get; set; }

        /// <summary>
        /// <p>flink version</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlinkVersion")]
        public string FlinkVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "OperationHandleId", this.OperationHandleId);
            this.SetParamSimple(map, prefix + "ResultUri", this.ResultUri);
            this.SetParamSimple(map, prefix + "FlinkVersion", this.FlinkVersion);
        }
    }
}

