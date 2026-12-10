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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DatasourceConnectionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Mysql数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mysql")]
        public MysqlInfo Mysql{ get; set; }

        /// <summary>
        /// <p>Hive数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hive")]
        public HiveInfo Hive{ get; set; }

        /// <summary>
        /// <p>Kafka数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kafka")]
        public KafkaInfo Kafka{ get; set; }

        /// <summary>
        /// <p>其他数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherDatasourceConnection")]
        public OtherDatasourceConnection OtherDatasourceConnection{ get; set; }

        /// <summary>
        /// <p>PostgreSQL数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostgreSql")]
        public DataSourceInfo PostgreSql{ get; set; }

        /// <summary>
        /// <p>SQLServer数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlServer")]
        public DataSourceInfo SqlServer{ get; set; }

        /// <summary>
        /// <p>ClickHouse数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClickHouse")]
        public DataSourceInfo ClickHouse{ get; set; }

        /// <summary>
        /// <p>Elasticsearch数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Elasticsearch")]
        public ElasticsearchInfo Elasticsearch{ get; set; }

        /// <summary>
        /// <p>TDSQL-PostgreSQL数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TDSQLPostgreSql")]
        public DataSourceInfo TDSQLPostgreSql{ get; set; }

        /// <summary>
        /// <p>Doris数据源连接的属性</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TCHouseD")]
        public TCHouseD TCHouseD{ get; set; }

        /// <summary>
        /// <p>TccHive数据目录连接信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TccHive")]
        public TccHive TccHive{ get; set; }

        /// <summary>
        /// <p>MongoDB 数据源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MongoDB")]
        public DataSourceInfo MongoDB{ get; set; }

        /// <summary>
        /// <p>TCHouseP数据源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TCHouseP")]
        public TCHousePInfo TCHouseP{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Mysql.", this.Mysql);
            this.SetParamObj(map, prefix + "Hive.", this.Hive);
            this.SetParamObj(map, prefix + "Kafka.", this.Kafka);
            this.SetParamObj(map, prefix + "OtherDatasourceConnection.", this.OtherDatasourceConnection);
            this.SetParamObj(map, prefix + "PostgreSql.", this.PostgreSql);
            this.SetParamObj(map, prefix + "SqlServer.", this.SqlServer);
            this.SetParamObj(map, prefix + "ClickHouse.", this.ClickHouse);
            this.SetParamObj(map, prefix + "Elasticsearch.", this.Elasticsearch);
            this.SetParamObj(map, prefix + "TDSQLPostgreSql.", this.TDSQLPostgreSql);
            this.SetParamObj(map, prefix + "TCHouseD.", this.TCHouseD);
            this.SetParamObj(map, prefix + "TccHive.", this.TccHive);
            this.SetParamObj(map, prefix + "MongoDB.", this.MongoDB);
            this.SetParamObj(map, prefix + "TCHouseP.", this.TCHouseP);
        }
    }
}

