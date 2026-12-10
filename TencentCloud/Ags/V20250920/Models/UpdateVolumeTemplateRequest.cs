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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class UpdateVolumeTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>稳定 VolumeTemplate ID，格式 volt-xxxxxxxx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplateId")]
        public string VolumeTemplateId{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>默认容量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCapacity")]
        public string DefaultCapacity{ get; set; }

        /// <summary>
        /// <p>Template 名称</p><p>和VolumeTemplateId 二选一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplateName")]
        public string VolumeTemplateName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeTemplateId", this.VolumeTemplateId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "DefaultCapacity", this.DefaultCapacity);
            this.SetParamSimple(map, prefix + "VolumeTemplateName", this.VolumeTemplateName);
        }
    }
}

