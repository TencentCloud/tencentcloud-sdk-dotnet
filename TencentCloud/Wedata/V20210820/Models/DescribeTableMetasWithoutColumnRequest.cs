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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribeTableMetasWithoutColumnRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分页页码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>分页大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>过滤字段:dbName-数据库名称bizCatalogIds-资产目录IDDataLayerUuid-数仓分层IDownerAccount-负责人IDassetStatus-资产状态：1-已上架 0-未上架assetLevel-资产等级：40-核心30-重要 20-一般 10-临时 msTypes-数据源类型：例如TENCENT_MYSQL-腾讯云MySQL，数据源类型ID可参考[  {    &quot;DisplayName&quot;: &quot;TCHouse-P&quot;,    &quot;Id&quot;: &quot;TCHOUSE_P&quot;  },  {    &quot;DisplayName&quot;: &quot;Iceberg&quot;,    &quot;Id&quot;: &quot;ICEBERG&quot;  },  {    &quot;DisplayName&quot;: &quot;Hive&quot;,    &quot;Id&quot;: &quot;HIVE&quot;  },  {    &quot;DisplayName&quot;: &quot;HBase&quot;,    &quot;Id&quot;: &quot;HBASE&quot;  },  {    &quot;DisplayName&quot;: &quot;DLC&quot;,    &quot;Id&quot;: &quot;DLC&quot;  },  {    &quot;DisplayName&quot;: &quot;腾讯云MySQL&quot;,    &quot;Id&quot;: &quot;TENCENT_MYSQL&quot;  },  {    &quot;DisplayName&quot;: &quot;TCHouse-D&quot;,    &quot;Id&quot;: &quot;TCHOUSE_D&quot;  },  {    &quot;DisplayName&quot;: &quot;TCHouse-C&quot;,    &quot;Id&quot;: &quot;TCHOUSE_C&quot;  },  {    &quot;DisplayName&quot;: &quot;EMR StarRocks&quot;,    &quot;Id&quot;: &quot;EMR_STARROCKS&quot;  },  {    &quot;DisplayName&quot;: &quot;Doris&quot;,    &quot;Id&quot;: &quot;DORIS&quot;  },  {    &quot;DisplayName&quot;: &quot;MySQL&quot;,    &quot;Id&quot;: &quot;MYSQL&quot;  },  {    &quot;DisplayName&quot;: &quot;Oracle&quot;,    &quot;Id&quot;: &quot;ORACLE&quot;  },  {    &quot;DisplayName&quot;: &quot;PostgreSQL&quot;,    &quot;Id&quot;: &quot;POSTGRE&quot;  },  {    &quot;DisplayName&quot;: &quot;SQL Server&quot;,    &quot;Id&quot;: &quot;SQLSERVER&quot;  },  {    &quot;DisplayName&quot;: &quot;TDSQL PostgreSQL&quot;,    &quot;Id&quot;: &quot;TDSQL_POSTGRE&quot;  },  {    &quot;DisplayName&quot;: &quot;Greenplum&quot;,    &quot;Id&quot;: &quot;GREENPLUM&quot;  },  {    &quot;DisplayName&quot;: &quot;StarRocks&quot;,    &quot;Id&quot;: &quot;STARROCKS&quot;  },  {    &quot;DisplayName&quot;: &quot;ClickHouse&quot;,    &quot;Id&quot;: &quot;CLICKHOUSE&quot;  },  {    &quot;DisplayName&quot;: &quot;INFLUXDB&quot;,    &quot;Id&quot;: &quot;INFLUXDB&quot;  },  {    &quot;DisplayName&quot;: &quot;达梦DM&quot;,    &quot;Id&quot;: &quot;DM&quot;  },  {    &quot;DisplayName&quot;: &quot;OceanBase&quot;,    &quot;Id&quot;: &quot;OCEANBASE&quot;  },  {    &quot;DisplayName&quot;: &quot;TDSQL MySQL&quot;,    &quot;Id&quot;: &quot;TDSQL_MYSQL&quot;  },  {    &quot;DisplayName&quot;: &quot;GaussDB&quot;,    &quot;Id&quot;: &quot;GAUSSDB&quot;  }]projectIds-归属项目IDkeyword-关键字，支持表名/表中文名/数据库名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// <p>排序字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderFields")]
        public OrderField[] OrderFields{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamArrayObj(map, prefix + "OrderFields.", this.OrderFields);
        }
    }
}

