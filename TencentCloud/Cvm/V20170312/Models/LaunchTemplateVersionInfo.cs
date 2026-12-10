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

namespace TencentCloud.Cvm.V20170312.Models
{
    using System.Collections.Generic;

    public class LaunchTemplateVersionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例启动模板版本号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LaunchTemplateVersion")]
        public ulong? LaunchTemplateVersion{ get; set; }

        /// <summary>
        /// 实例启动模板版本数据详情。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LaunchTemplateVersionData")]
        public LaunchTemplateVersionData LaunchTemplateVersionData{ get; set; }

        /// <summary>
        /// 实例启动模板版本创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// 实例启动模板ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LaunchTemplateId")]
        public string LaunchTemplateId{ get; set; }

        /// <summary>
        /// 是否为默认启动模板版本。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefaultVersion")]
        public bool? IsDefaultVersion{ get; set; }

        /// <summary>
        /// 实例启动模板版本描述信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LaunchTemplateVersionDescription")]
        public string LaunchTemplateVersionDescription{ get; set; }

        /// <summary>
        /// 创建者的AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedBy")]
        public string CreatedBy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LaunchTemplateVersion", this.LaunchTemplateVersion);
            this.SetParamObj(map, prefix + "LaunchTemplateVersionData.", this.LaunchTemplateVersionData);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "LaunchTemplateId", this.LaunchTemplateId);
            this.SetParamSimple(map, prefix + "IsDefaultVersion", this.IsDefaultVersion);
            this.SetParamSimple(map, prefix + "LaunchTemplateVersionDescription", this.LaunchTemplateVersionDescription);
            this.SetParamSimple(map, prefix + "CreatedBy", this.CreatedBy);
        }
    }
}

