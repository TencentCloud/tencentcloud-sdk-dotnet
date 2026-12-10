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

namespace TencentCloud.Dbs.V20211108.Models
{
    using System.Collections.Generic;

    public class ConfigureBackupPlanRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 备份计划 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupPlanId")]
        public string BackupPlanId{ get; set; }

        /// <summary>
        /// 备份计划名称。支持数字、英文大小写字母、中文以及特殊字符_-./()（）[]+=：:@,且长度不能超过60。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupPlanName")]
        public string BackupPlanName{ get; set; }

        /// <summary>
        /// 全量备份并发数上限。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpperParallel")]
        public long? UpperParallel{ get; set; }

        /// <summary>
        /// 备份源实例信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceEndPoint")]
        public BackupEndpoint SourceEndPoint{ get; set; }

        /// <summary>
        /// 备份对象信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupObject")]
        public BackupObject BackupObject{ get; set; }

        /// <summary>
        /// 备份策略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupStrategy")]
        public BackupStrategy BackupStrategy{ get; set; }

        /// <summary>
        /// 加密信息。当需要使用SSE-KMS需要传入该值，你可以通过 KMS 的 GenerateDataKey 接口生成。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlainText")]
        public string PlainText{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupPlanId", this.BackupPlanId);
            this.SetParamSimple(map, prefix + "BackupPlanName", this.BackupPlanName);
            this.SetParamSimple(map, prefix + "UpperParallel", this.UpperParallel);
            this.SetParamObj(map, prefix + "SourceEndPoint.", this.SourceEndPoint);
            this.SetParamObj(map, prefix + "BackupObject.", this.BackupObject);
            this.SetParamObj(map, prefix + "BackupStrategy.", this.BackupStrategy);
            this.SetParamSimple(map, prefix + "PlainText", this.PlainText);
        }
    }
}

