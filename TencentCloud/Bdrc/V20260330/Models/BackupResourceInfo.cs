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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class BackupResourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源类型</p><p>枚举值：</p><ul><li>CVM_AGENT： CVM文件备份</li><li>COS_AGENT： COS备份</li><li>CFS_AGENT： CFS文件备份</li><li>INSTANCE： CVM整机备份</li><li>LOCAL_CVM_AGENT： 云下本地虚拟机/物理机文件备份</li><li>LOCAL_CFS_AGENT： 云下本地NAS备份</li><li>LOCAL_COS_AGENT： 云下/第三方对象存储备份</li></ul><p>注：未登记的存量内部值可能原样返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>资源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceIds")]
        public string[] ResourceIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamArraySimple(map, prefix + "ResourceIds.", this.ResourceIds);
        }
    }
}

