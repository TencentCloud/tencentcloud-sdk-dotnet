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

namespace TencentCloud.Mmps.V20200710.Models
{
    using System.Collections.Generic;

    public class CreateFlySecMiniAppScanTaskRepeatRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 小程序AppID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiniAppID")]
        public string MiniAppID{ get; set; }

        /// <summary>
        /// 诊断模式 1:基础诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public long? Mode{ get; set; }

        /// <summary>
        /// 原任务id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgTaskID")]
        public string OrgTaskID{ get; set; }

        /// <summary>
        /// 小程序测试账号(自有账号体系需提供,其他情况不需要)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiniAppTestAccount")]
        public string MiniAppTestAccount{ get; set; }

        /// <summary>
        /// 小程序测试密码(自有账号体系需提供,其他情况不需要)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiniAppTestPwd")]
        public string MiniAppTestPwd{ get; set; }

        /// <summary>
        /// 诊断扫描版本 0:正式版 1:体验版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanVersion")]
        public long? ScanVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MiniAppID", this.MiniAppID);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "OrgTaskID", this.OrgTaskID);
            this.SetParamSimple(map, prefix + "MiniAppTestAccount", this.MiniAppTestAccount);
            this.SetParamSimple(map, prefix + "MiniAppTestPwd", this.MiniAppTestPwd);
            this.SetParamSimple(map, prefix + "ScanVersion", this.ScanVersion);
        }
    }
}

