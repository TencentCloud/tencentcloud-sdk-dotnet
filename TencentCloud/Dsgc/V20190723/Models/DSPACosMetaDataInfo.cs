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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class DSPACosMetaDataInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// COS桶名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bucket")]
        public string Bucket{ get; set; }

        /// <summary>
        /// COS桶创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 1 -- 有效，0 -- 无效，资源可能已被删除。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Valid")]
        public long? Valid{ get; set; }

        /// <summary>
        /// DSPA为COS资源生成的资源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// COS资源所处的地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public string ResourceRegion{ get; set; }

        /// <summary>
        /// COS桶绑定状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindStatus")]
        public string BindStatus{ get; set; }

        /// <summary>
        /// COS桶存储量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public float? Storage{ get; set; }

        /// <summary>
        /// 治理授权状态，0:关闭 1：开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GovernAuthStatus")]
        public long? GovernAuthStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Bucket", this.Bucket);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Valid", this.Valid);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "BindStatus", this.BindStatus);
            this.SetParamSimple(map, prefix + "Storage", this.Storage);
            this.SetParamSimple(map, prefix + "GovernAuthStatus", this.GovernAuthStatus);
        }
    }
}

