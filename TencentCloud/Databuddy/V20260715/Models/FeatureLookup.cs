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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class FeatureLookup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 特征表全名（必填，三段式：catalog.schema.table_name），可通过 ListCatalogs、ListSchemas、ListTables 接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// 关联键（必填），列名可通过 GetTable 接口获取（返回 Table.Columns[].Name）；事实表中用于 join 特征表 primary key 的列名；事实表与特征表 PK 列名一致时填一个，不一致时数量需与特征表 PK 一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LookupKey")]
        public string[] LookupKey{ get; set; }

        /// <summary>
        /// 时间戳关联键（可选，TimeSeries 特征表 / point-in-time join 时必填），列名可通过 GetTable 接口获取（返回 Table.Columns[].Name）；时序预测场景下若不指定，运行时默认使用事实表的 TimestampColumn
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimestampLookupKey")]
        public string TimestampLookupKey{ get; set; }

        /// <summary>
        /// 特征列名列表，列名可通过 GetTable 接口获取（返回 Table.Columns[].Name）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeatureNames")]
        public string[] FeatureNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamArraySimple(map, prefix + "LookupKey.", this.LookupKey);
            this.SetParamSimple(map, prefix + "TimestampLookupKey", this.TimestampLookupKey);
            this.SetParamArraySimple(map, prefix + "FeatureNames.", this.FeatureNames);
        }
    }
}

