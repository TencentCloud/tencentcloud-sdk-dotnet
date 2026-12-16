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

    public class DescribeProcessListV2Request : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务产品类型，支持值包括：mysql（云数据库 MySQL）、cynosdb（云原生数据库 CynosDB）、tdstore（TDSQL TDStore）、postgres（云数据库 PostgreSQL）、mongodb（云数据库 MongoDB）、redis（云数据库 Redis）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>实例节点ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNodeId")]
        public string InstanceNodeId{ get; set; }

        /// <summary>
        /// <p>节点ID列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIds")]
        public string[] NodeIds{ get; set; }

        /// <summary>
        /// <p>查询数目，默认为20。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>是否返回统计信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Statistics")]
        public bool? Statistics{ get; set; }

        /// <summary>
        /// <p>MySQL系列产品(mysql, cynosdb, dcdb, mariadb, tdstore, dbbrain-mysql)特有参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mysql")]
        public DescribeProcessListMysqlParams Mysql{ get; set; }

        /// <summary>
        /// <p>MongoDB特有参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mongodb")]
        public DescribeProcessListMongodbParams Mongodb{ get; set; }

        /// <summary>
        /// <p>PostgreSQL特有参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Postgres")]
        public DescribeProcessListPostgresParams Postgres{ get; set; }

        /// <summary>
        /// <p>Redis特有参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Redis")]
        public DescribeProcessListRedisParams Redis{ get; set; }

        /// <summary>
        /// <p>SQL Server特有参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sqlserver")]
        public DescribeProcessListSqlServerParams Sqlserver{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceNodeId", this.InstanceNodeId);
            this.SetParamArraySimple(map, prefix + "NodeIds.", this.NodeIds);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Statistics", this.Statistics);
            this.SetParamObj(map, prefix + "Mysql.", this.Mysql);
            this.SetParamObj(map, prefix + "Mongodb.", this.Mongodb);
            this.SetParamObj(map, prefix + "Postgres.", this.Postgres);
            this.SetParamObj(map, prefix + "Redis.", this.Redis);
            this.SetParamObj(map, prefix + "Sqlserver.", this.Sqlserver);
        }
    }
}

