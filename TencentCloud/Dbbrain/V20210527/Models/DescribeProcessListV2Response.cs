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

    public class DescribeProcessListV2Response : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>MySQL系列产品（mysql/cynosdb/tdstore/dcdb/mariadb）的会话列表结果。当产品为 mysql/cynosdb/tdstore/dcdb/mariadb 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MysqlResult")]
        public MysqlProcessResult MysqlResult{ get; set; }

        /// <summary>
        /// <p>MongoDB产品的会话列表结果。当产品为 mongodb 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MongodbResult")]
        public MongodbProcessResult MongodbResult{ get; set; }

        /// <summary>
        /// <p>PostgreSQL产品的会话列表结果。当产品为 postgres 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostgresResult")]
        public PostgresProcessResult PostgresResult{ get; set; }

        /// <summary>
        /// <p>Redis产品的会话列表结果。当产品为 redis 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisResult")]
        public RedisProcessResult RedisResult{ get; set; }

        /// <summary>
        /// <p>SQL Server产品的会话列表结果。当产品为 sqlserver 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlserverResult")]
        public SqlServerProcessResult SqlserverResult{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "MysqlResult.", this.MysqlResult);
            this.SetParamObj(map, prefix + "MongodbResult.", this.MongodbResult);
            this.SetParamObj(map, prefix + "PostgresResult.", this.PostgresResult);
            this.SetParamObj(map, prefix + "RedisResult.", this.RedisResult);
            this.SetParamObj(map, prefix + "SqlserverResult.", this.SqlserverResult);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

