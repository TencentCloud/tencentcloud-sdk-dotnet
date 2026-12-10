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

namespace TencentCloud.Chdfs.V20201112.Models
{
    using System.Collections.Generic;

    public class ModifyMountPointRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>挂载点ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPointId")]
        public string MountPointId{ get; set; }

        /// <summary>
        /// <p>挂载点名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPointName")]
        public string MountPointName{ get; set; }

        /// <summary>
        /// <p>挂载点状态</p><p>枚举值：</p><ul><li>1： 打开</li><li>2： 关闭</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPointStatus")]
        public ulong? MountPointStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MountPointId", this.MountPointId);
            this.SetParamSimple(map, prefix + "MountPointName", this.MountPointName);
            this.SetParamSimple(map, prefix + "MountPointStatus", this.MountPointStatus);
        }
    }
}

