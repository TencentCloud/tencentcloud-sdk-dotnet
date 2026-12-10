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

namespace TencentCloud.Goosefs.V20220519.Models
{
    using System.Collections.Generic;

    public class ExpandCapacityRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件系统ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// 新增扩容的系统容量(单位 GiB)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpandedCapacity")]
        public ulong? ExpandedCapacity{ get; set; }

        /// <summary>
        /// 容量修改类型：add/sub
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyType")]
        public string ModifyType{ get; set; }

        /// <summary>
        /// 是否是快速扩容,只针对部分model有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RapidExpansion")]
        public bool? RapidExpansion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "ExpandedCapacity", this.ExpandedCapacity);
            this.SetParamSimple(map, prefix + "ModifyType", this.ModifyType);
            this.SetParamSimple(map, prefix + "RapidExpansion", this.RapidExpansion);
        }
    }
}

