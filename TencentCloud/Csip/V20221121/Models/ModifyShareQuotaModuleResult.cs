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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ModifyShareQuotaModuleResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 计费模块
        /// 枚举值：
        /// AKSK：云API异常监测
        /// DNS：DNS威胁监测
        /// SDL：日志分析
        /// DSPM：数据安全态势管理
        /// CSPM：云安全态势管理
        /// CWP：主机安全
        /// IMAGE_SCAN：容器镜像扫描
        /// CONTAINER：容器安全
        /// NET_SCAN：网络漏洞扫描
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 该模块是否写入成功。true 表示成功，false 表示失败，失败原因见 Msg。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public bool? Status{ get; set; }

        /// <summary>
        /// 模块级结果说明。写入成功为 success；传入账号被全部剔除时为 all shared appids skipped；失败时为失败原因（如 no active order）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Msg")]
        public string Msg{ get; set; }

        /// <summary>
        /// 该模块实际写入共享的账号 AppID 列表（已剔除冲突账号）。最多为组织成员数，不支持重复；模块失败时为空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessAppIDList")]
        public long?[] SuccessAppIDList{ get; set; }

        /// <summary>
        /// 该模块被剔除的账号及原因列表。最多为组织成员数；无剔除时为空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkippedAppIDList")]
        public SkippedAppInfo[] SkippedAppIDList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Msg", this.Msg);
            this.SetParamArraySimple(map, prefix + "SuccessAppIDList.", this.SuccessAppIDList);
            this.SetParamArrayObj(map, prefix + "SkippedAppIDList.", this.SkippedAppIDList);
        }
    }
}

