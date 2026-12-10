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

    public class CreateRedisBigKeyAnalysisTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例 ID。可通过 <a href="https://cloud.tencent.com/document/api/1130/57798">DescribeDiagDBInstances</a> 接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>服务产品类型，支持值包括 &quot;redis&quot; - 云数据库 Redis。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>分片节点序号列表。当列表为空时，选择所有分片节点。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardIds")]
        public long?[] ShardIds{ get; set; }

        /// <summary>
        /// <p>Top Key前缀的分隔符列表。<br>目前仅支持以下分割符：[&quot;,&quot;, &quot;;&quot;, &quot;:&quot;, &quot;_&quot;, &quot;-&quot;, &quot;+&quot;, &quot;@&quot;, &quot;=&quot;, &quot;|&quot;, &quot;#&quot;, &quot;.&quot;]，当列表为空时，默认选择所有分隔符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyDelimiterList")]
        public string[] KeyDelimiterList{ get; set; }

        /// <summary>
        /// <p>历史备份文件ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupId")]
        public string BackupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamArraySimple(map, prefix + "ShardIds.", this.ShardIds);
            this.SetParamArraySimple(map, prefix + "KeyDelimiterList.", this.KeyDelimiterList);
            this.SetParamSimple(map, prefix + "BackupId", this.BackupId);
        }
    }
}

