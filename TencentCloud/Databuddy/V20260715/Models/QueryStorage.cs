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

    public class QueryStorage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SQL脚本内容，Content 必须改传 base64</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>存储path</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoragePath")]
        public string StoragePath{ get; set; }

        /// <summary>
        /// <p>存储类型，参考 platform_business.Workspace.StorageType</p><p>枚举值：</p><ul><li>1： 读/写请求中携带文件内容</li><li>2： 存储是cos</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public long? StorageType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "StoragePath", this.StoragePath);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
        }
    }
}

