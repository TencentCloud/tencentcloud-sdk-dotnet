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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class DetectDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>请求时间戳。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReqTime")]
        public string ReqTime{ get; set; }

        /// <summary>
        /// <p>本次活体一比一请求的唯一标记。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Seq")]
        public string Seq{ get; set; }

        /// <summary>
        /// <p>参与本次活体一比一的身份证号。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Idcard")]
        public string Idcard{ get; set; }

        /// <summary>
        /// <p>参与本次活体一比一的姓名。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>本次活体一比一的相似度。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sim")]
        public string Sim{ get; set; }

        /// <summary>
        /// <p>本次活体一比一是否收费</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNeedCharge")]
        public bool? IsNeedCharge{ get; set; }

        /// <summary>
        /// <p>本次活体一比一最终结果。0为成功</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Errcode")]
        public long? Errcode{ get; set; }

        /// <summary>
        /// <p>本次活体一比一最终结果描述。（仅描述用，文案更新时不会通知。）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Errmsg")]
        public string Errmsg{ get; set; }

        /// <summary>
        /// <p>本次活体结果。0为成功</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Livestatus")]
        public long? Livestatus{ get; set; }

        /// <summary>
        /// <p>本次活体结果描述。（仅描述用，文案更新时不会通知。）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Livemsg")]
        public string Livemsg{ get; set; }

        /// <summary>
        /// <p>本次一比一结果。0为成功</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comparestatus")]
        public long? Comparestatus{ get; set; }

        /// <summary>
        /// <p>本次一比一结果描述。（仅描述用，文案更新时不会通知。）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comparemsg")]
        public string Comparemsg{ get; set; }

        /// <summary>
        /// <p>比对库源类型。包括：商业库；业务方自有库（用户上传照片、客户的混合库、混合部署库）；二次验证库；人工审核库；</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompareLibType")]
        public string CompareLibType{ get; set; }

        /// <summary>
        /// <p>枚举活体检测类型：<br>0：未知<br>1：数字活体<br>2：动作活体<br>3：静默活体<br>4：一闪活体（动作+光线）<br>5: 远近活体</p><p>枚举值：</p><ul><li>0： 未知</li><li>1： 数字活体</li><li>2： 动作活体</li><li>3： 静默活体</li><li>4： 一闪活体（动作+光线）</li><li>5： 远近活体</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LivenessMode")]
        public ulong? LivenessMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ReqTime", this.ReqTime);
            this.SetParamSimple(map, prefix + "Seq", this.Seq);
            this.SetParamSimple(map, prefix + "Idcard", this.Idcard);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Sim", this.Sim);
            this.SetParamSimple(map, prefix + "IsNeedCharge", this.IsNeedCharge);
            this.SetParamSimple(map, prefix + "Errcode", this.Errcode);
            this.SetParamSimple(map, prefix + "Errmsg", this.Errmsg);
            this.SetParamSimple(map, prefix + "Livestatus", this.Livestatus);
            this.SetParamSimple(map, prefix + "Livemsg", this.Livemsg);
            this.SetParamSimple(map, prefix + "Comparestatus", this.Comparestatus);
            this.SetParamSimple(map, prefix + "Comparemsg", this.Comparemsg);
            this.SetParamSimple(map, prefix + "CompareLibType", this.CompareLibType);
            this.SetParamSimple(map, prefix + "LivenessMode", this.LivenessMode);
        }
    }
}

