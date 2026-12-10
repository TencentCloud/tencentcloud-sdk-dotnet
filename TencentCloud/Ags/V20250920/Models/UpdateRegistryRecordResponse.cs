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

    public class UpdateRegistryRecordResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>更新后的 Record。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Record")]
        public CloudRecord Record{ get; set; }

        /// <summary>
        /// <p>Version 创建模式返回：本次创建的新 Version。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public CloudRecordVersion Version{ get; set; }

        /// <summary>
        /// <p>Version 创建模式且 SkillSource.Type=TAR_PACKAGE 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadURL")]
        public string UploadURL{ get; set; }

        /// <summary>
        /// <p>Version 创建模式且 SkillSource.Type=TAR_PACKAGE 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>Version 创建模式且 SkillSource.Type=TAR_PACKAGE 时返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentStatus")]
        public string ContentStatus{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Record.", this.Record);
            this.SetParamObj(map, prefix + "Version.", this.Version);
            this.SetParamSimple(map, prefix + "UploadURL", this.UploadURL);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "ContentStatus", this.ContentStatus);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

