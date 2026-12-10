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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class PartitionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分区ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionId")]
        public long? PartitionId{ get; set; }

        /// <summary>
        /// 分区的状态（readwrite或者是readonly）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 分区哈希键起始key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InclusiveBeginKey")]
        public string InclusiveBeginKey{ get; set; }

        /// <summary>
        /// 分区哈希键结束key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveEndKey")]
        public string ExclusiveEndKey{ get; set; }

        /// <summary>
        /// 分区创建时间
        /// 时间格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 只读分区数据停止写入时间
        /// 时间格式：yyyy-MM-dd HH:mm:ss
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastWriteTime")]
        public string LastWriteTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PartitionId", this.PartitionId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "InclusiveBeginKey", this.InclusiveBeginKey);
            this.SetParamSimple(map, prefix + "ExclusiveEndKey", this.ExclusiveEndKey);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "LastWriteTime", this.LastWriteTime);
        }
    }
}

