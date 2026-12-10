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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class PostgreSQLParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// PostgreSQL的数据库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Database")]
        public string Database{ get; set; }

        /// <summary>
        /// PostgreSQL的数据表名称，"*"为所监听的所有数据库中的非系统表，可以","间隔，监听多个数据表，但数据表需要以"Schema名.数据表名"的格式进行填写，需要填入正则表达式时，格式为"Schema名\\.数据表名"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Table")]
        public string Table{ get; set; }

        /// <summary>
        /// 该PostgreSQL在连接管理内的Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resource")]
        public string Resource{ get; set; }

        /// <summary>
        /// 插件名(decoderbufs/pgoutput)，默认为decoderbufs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginName")]
        public string PluginName{ get; set; }

        /// <summary>
        /// 复制存量信息(never增量, initial全量)，默认为initial
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotMode")]
        public string SnapshotMode{ get; set; }

        /// <summary>
        /// 上游数据格式(JSON/Debezium), 当数据库同步模式为默认字段匹配时,必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFormat")]
        public string DataFormat{ get; set; }

        /// <summary>
        /// "INSERT" 表示使用 Insert 模式插入，"UPSERT" 表示使用 Upsert 模式插入
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataTargetInsertMode")]
        public string DataTargetInsertMode{ get; set; }

        /// <summary>
        /// 当 "DataInsertMode"="UPSERT" 时，传入当前 upsert 时依赖的主键
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataTargetPrimaryKeyField")]
        public string DataTargetPrimaryKeyField{ get; set; }

        /// <summary>
        /// 表与消息间的映射关系
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataTargetRecordMapping")]
        public RecordMapping[] DataTargetRecordMapping{ get; set; }

        /// <summary>
        /// 是否抛弃解析失败的消息，默认为true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DropInvalidMessage")]
        public bool? DropInvalidMessage{ get; set; }

        /// <summary>
        /// 输入的table是否为正则表达式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTableRegular")]
        public bool? IsTableRegular{ get; set; }

        /// <summary>
        /// 格式：库1.表1:字段1,字段2;库2.表2:字段2，表之间;（分号）隔开，字段之间,（逗号）隔开。不指定的表默认取表的主键
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyColumns")]
        public string KeyColumns{ get; set; }

        /// <summary>
        /// 如果该值为 true，则消息中会携带消息结构体对应的schema，如果该值为false则不会携带
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordWithSchema")]
        public bool? RecordWithSchema{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Database", this.Database);
            this.SetParamSimple(map, prefix + "Table", this.Table);
            this.SetParamSimple(map, prefix + "Resource", this.Resource);
            this.SetParamSimple(map, prefix + "PluginName", this.PluginName);
            this.SetParamSimple(map, prefix + "SnapshotMode", this.SnapshotMode);
            this.SetParamSimple(map, prefix + "DataFormat", this.DataFormat);
            this.SetParamSimple(map, prefix + "DataTargetInsertMode", this.DataTargetInsertMode);
            this.SetParamSimple(map, prefix + "DataTargetPrimaryKeyField", this.DataTargetPrimaryKeyField);
            this.SetParamArrayObj(map, prefix + "DataTargetRecordMapping.", this.DataTargetRecordMapping);
            this.SetParamSimple(map, prefix + "DropInvalidMessage", this.DropInvalidMessage);
            this.SetParamSimple(map, prefix + "IsTableRegular", this.IsTableRegular);
            this.SetParamSimple(map, prefix + "KeyColumns", this.KeyColumns);
            this.SetParamSimple(map, prefix + "RecordWithSchema", this.RecordWithSchema);
        }
    }
}

