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

    public class RedisKeySpaceData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// key名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// key类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// key编码方式。包括 int、string、linkedlist、hashtable、skiplist、zipmap、ziplist、intset、quicklist、listpack。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encoding")]
        public string Encoding{ get; set; }

        /// <summary>
        /// key过期时间戳（毫秒），0代表未设置过期时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public long? ExpireTime{ get; set; }

        /// <summary>
        /// key内存大小，单位Byte。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Length")]
        public long? Length{ get; set; }

        /// <summary>
        /// 元素个数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemCount")]
        public long? ItemCount{ get; set; }

        /// <summary>
        /// 最大元素长度。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxElementSize")]
        public long? MaxElementSize{ get; set; }

        /// <summary>
        /// 平均元素长度。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AveElementSize")]
        public long? AveElementSize{ get; set; }

        /// <summary>
        /// 所属分片序号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardId")]
        public string ShardId{ get; set; }

        /// <summary>
        /// key所属数据库编号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Db")]
        public long? Db{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Encoding", this.Encoding);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "Length", this.Length);
            this.SetParamSimple(map, prefix + "ItemCount", this.ItemCount);
            this.SetParamSimple(map, prefix + "MaxElementSize", this.MaxElementSize);
            this.SetParamSimple(map, prefix + "AveElementSize", this.AveElementSize);
            this.SetParamSimple(map, prefix + "ShardId", this.ShardId);
            this.SetParamSimple(map, prefix + "Db", this.Db);
        }
    }
}

