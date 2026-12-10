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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class VolumeClaimTemplatesOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// StorageClass名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageClass")]
        public string StorageClass{ get; set; }

        /// <summary>
        /// 访问模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessModes")]
        public string[] AccessModes{ get; set; }

        /// <summary>
        /// 卷空间的预占声明
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageRequest")]
        public long? StorageRequest{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StorageClass", this.StorageClass);
            this.SetParamArraySimple(map, prefix + "AccessModes.", this.AccessModes);
            this.SetParamSimple(map, prefix + "StorageRequest", this.StorageRequest);
        }
    }
}

