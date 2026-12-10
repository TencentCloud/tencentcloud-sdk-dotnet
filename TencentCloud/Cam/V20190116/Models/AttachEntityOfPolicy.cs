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

namespace TencentCloud.Cam.V20190116.Models
{
    using System.Collections.Generic;

    public class AttachEntityOfPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实体ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 实体名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 实体Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public ulong? Uin{ get; set; }

        /// <summary>
        /// 关联类型。1 用户关联 ； 2 用户组关联 3 角色关联
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedType")]
        public ulong? RelatedType{ get; set; }

        /// <summary>
        /// 策略关联时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttachmentTime")]
        public string AttachmentTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "RelatedType", this.RelatedType);
            this.SetParamSimple(map, prefix + "AttachmentTime", this.AttachmentTime);
        }
    }
}

