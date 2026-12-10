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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class CosOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文件系统本地挂载路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalPath")]
        public string LocalPath{ get; set; }

        /// <summary>
        /// <p>COS桶地址，可以在COS桶详情页查看。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemotePath")]
        public string RemotePath{ get; set; }

        /// <summary>
        /// <p>cosfs2挂载工具支持的参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountParamsOption")]
        public string MountParamsOption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LocalPath", this.LocalPath);
            this.SetParamSimple(map, prefix + "RemotePath", this.RemotePath);
            this.SetParamSimple(map, prefix + "MountParamsOption", this.MountParamsOption);
        }
    }
}

