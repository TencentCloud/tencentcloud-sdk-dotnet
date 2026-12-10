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

namespace TencentCloud.Dcdb.V20180411.Models
{
    using System.Collections.Generic;

    public class AddShardConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>新增分片的数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardCount")]
        public long? ShardCount{ get; set; }

        /// <summary>
        /// <p>分片内存大小，单位 GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardMemory")]
        public long? ShardMemory{ get; set; }

        /// <summary>
        /// <p>分片存储大小，单位 GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardStorage")]
        public long? ShardStorage{ get; set; }

        /// <summary>
        /// <p>DCN实例的规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DcnInsShardConfigs")]
        public DcnInsShardConfig[] DcnInsShardConfigs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ShardCount", this.ShardCount);
            this.SetParamSimple(map, prefix + "ShardMemory", this.ShardMemory);
            this.SetParamSimple(map, prefix + "ShardStorage", this.ShardStorage);
            this.SetParamArrayObj(map, prefix + "DcnInsShardConfigs.", this.DcnInsShardConfigs);
        }
    }
}

