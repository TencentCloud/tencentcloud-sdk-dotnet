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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class ModifyOrderAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 授权类型 0 专业版-按量计费, 1专业版-包年包月 , 2 旗舰版-包年包月
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseType")]
        public ulong? LicenseType{ get; set; }

        /// <summary>
        /// 资源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 可编辑的属性名称 ,当前支持的有: 
        /// alias 资源别名
        /// projectId 项目ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttrName")]
        public string AttrName{ get; set; }

        /// <summary>
        /// 属性值
        /// AttrName=alias时,任意字符串,最大字符15长度
        /// AttrName=projectId时,项目ID必须是真实存在的
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttrValue")]
        public string AttrValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LicenseType", this.LicenseType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "AttrName", this.AttrName);
            this.SetParamSimple(map, prefix + "AttrValue", this.AttrValue);
        }
    }
}

