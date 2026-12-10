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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class DeviceType : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备类型编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// 设备类型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 父设备类型编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentCode")]
        public string ParentCode{ get; set; }

        /// <summary>
        /// 父设备类型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentName")]
        public string ParentName{ get; set; }

        /// <summary>
        /// 是否子系统，1是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSubsystem")]
        public long? IsSubsystem{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ParentCode", this.ParentCode);
            this.SetParamSimple(map, prefix + "ParentName", this.ParentName);
            this.SetParamSimple(map, prefix + "IsSubsystem", this.IsSubsystem);
        }
    }
}

