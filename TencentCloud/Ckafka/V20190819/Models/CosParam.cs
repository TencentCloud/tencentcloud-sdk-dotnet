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

    public class CosParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>cos 存储桶名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// <p>地域代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>对象名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectKey")]
        public string ObjectKey{ get; set; }

        /// <summary>
        /// <p>汇聚消息量的大小（单位：MB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AggregateBatchSize")]
        public ulong? AggregateBatchSize{ get; set; }

        /// <summary>
        /// <p>汇聚的时间间隔（单位：小时）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AggregateInterval")]
        public ulong? AggregateInterval{ get; set; }

        /// <summary>
        /// <p>消息汇聚后的文件格式（支持csv, json）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormatOutputType")]
        public string FormatOutputType{ get; set; }

        /// <summary>
        /// <p>转储的对象目录前缀</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectKeyPrefix")]
        public string ObjectKeyPrefix{ get; set; }

        /// <summary>
        /// <p>根据strptime 时间格式化的分区格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectoryTimeFormat")]
        public string DirectoryTimeFormat{ get; set; }

        /// <summary>
        /// <p>时间时区, 默认 UTC+08:00</p><p>参数格式：UTC+08:00</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timezone")]
        public string Timezone{ get; set; }

        /// <summary>
        /// <p>源数据解析格式</p><p>枚举值：</p><ul><li>JSON： JSON格式</li><li>Debezium： Debezium格式</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDataFormat")]
        public string SourceDataFormat{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ObjectKey", this.ObjectKey);
            this.SetParamSimple(map, prefix + "AggregateBatchSize", this.AggregateBatchSize);
            this.SetParamSimple(map, prefix + "AggregateInterval", this.AggregateInterval);
            this.SetParamSimple(map, prefix + "FormatOutputType", this.FormatOutputType);
            this.SetParamSimple(map, prefix + "ObjectKeyPrefix", this.ObjectKeyPrefix);
            this.SetParamSimple(map, prefix + "DirectoryTimeFormat", this.DirectoryTimeFormat);
            this.SetParamSimple(map, prefix + "Timezone", this.Timezone);
            this.SetParamSimple(map, prefix + "SourceDataFormat", this.SourceDataFormat);
        }
    }
}

