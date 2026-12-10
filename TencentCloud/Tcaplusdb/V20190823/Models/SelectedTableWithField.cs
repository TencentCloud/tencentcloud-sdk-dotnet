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

namespace TencentCloud.Tcaplusdb.V20190823.Models
{
    using System.Collections.Generic;

    public class SelectedTableWithField : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 表所属表格组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableGroupId")]
        public string TableGroupId{ get; set; }

        /// <summary>
        /// 表格名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// 表实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableInstanceId")]
        public string TableInstanceId{ get; set; }

        /// <summary>
        /// 表格描述语言类型：`PROTO`或`TDR`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableIdlType")]
        public string TableIdlType{ get; set; }

        /// <summary>
        /// 表格数据结构类型：`GENERIC`或`LIST`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableType")]
        public string TableType{ get; set; }

        /// <summary>
        /// 待创建索引、缓写、数据订阅的字段列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedFields")]
        public FieldInfo[] SelectedFields{ get; set; }

        /// <summary>
        /// 索引分片数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardNum")]
        public ulong? ShardNum{ get; set; }

        /// <summary>
        /// ckafka实例信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaInfo")]
        public KafkaInfo KafkaInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableGroupId", this.TableGroupId);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "TableInstanceId", this.TableInstanceId);
            this.SetParamSimple(map, prefix + "TableIdlType", this.TableIdlType);
            this.SetParamSimple(map, prefix + "TableType", this.TableType);
            this.SetParamArrayObj(map, prefix + "SelectedFields.", this.SelectedFields);
            this.SetParamSimple(map, prefix + "ShardNum", this.ShardNum);
            this.SetParamObj(map, prefix + "KafkaInfo.", this.KafkaInfo);
        }
    }
}

